using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

public static class ServiceProxyFactory2 {
  /// <summary>
  /// Creates a service adapter using the callback pattern to access the inner service.
  /// Instead of creating an inner service directly, this uses a callback that provides
  /// the inner service instance to execute operations on.
  /// </summary>
  /// <typeparam name="TServiceInterface">The service interface to implement</typeparam>
  /// <typeparam name="TInnerService">The inner service type to delegate to</typeparam>
  /// <param name="callOnInnerService">Callback that provides access to the inner service</param>
  /// <param name="factoryParamName">Name of the parameter to extract from interface methods</param>
  /// <returns>A proxy instance implementing TServiceInterface</returns>
  public static TServiceInterface CreateCallbackAdapter<TServiceInterface, TInnerService>(
      Action<string, Action<TInnerService>> callOnInnerService,
      string factoryParamName)
      where TServiceInterface : class
      where TInnerService : class {
    if (!typeof(TServiceInterface).IsInterface) {
      throw new ArgumentException("TServiceInterface must be an interface type", nameof(TServiceInterface));
    }

    if (string.IsNullOrEmpty(factoryParamName)) {
      throw new ArgumentException("Factory parameter name cannot be null or empty", nameof(factoryParamName));
    }

    // Setup dynamic assembly and module
    var assemblyName = new AssemblyName($"DynamicProxyAssembly_{Guid.NewGuid()}");
    var assemblyBuilder = AssemblyBuilder.DefineDynamicAssembly(assemblyName, AssemblyBuilderAccess.Run);
    var moduleBuilder = assemblyBuilder.DefineDynamicModule("DynamicProxyModule");

    // Define the proxy type
    var typeBuilder = moduleBuilder.DefineType(
        $"CallbackAdapter_{typeof(TServiceInterface).Name}_{typeof(TInnerService).Name}_{Guid.NewGuid()}",
        TypeAttributes.Public | TypeAttributes.Class,
        typeof(object),
        new[] { typeof(TServiceInterface) });

    // Define field to hold the callback
    var callbackField = typeBuilder.DefineField(
        "_callback",
        typeof(Action<string, Action<TInnerService>>),
        FieldAttributes.Private | FieldAttributes.InitOnly);

    // Define field to store the factory parameter name
    var factoryParamNameField = typeBuilder.DefineField(
        "_factoryParamName",
        typeof(string),
        FieldAttributes.Private | FieldAttributes.InitOnly);

    // Define constructor
    var constructorBuilder = typeBuilder.DefineConstructor(
        MethodAttributes.Public,
        CallingConventions.Standard,
        new[] { typeof(Action<string, Action<TInnerService>>), typeof(string) });

    var ilGenerator = constructorBuilder.GetILGenerator();
    ilGenerator.Emit(OpCodes.Ldarg_0);
    ilGenerator.Emit(OpCodes.Call, typeof(object).GetConstructor(Type.EmptyTypes));

    // Store callback
    ilGenerator.Emit(OpCodes.Ldarg_0);
    ilGenerator.Emit(OpCodes.Ldarg_1);
    ilGenerator.Emit(OpCodes.Stfld, callbackField);

    // Store factory parameter name
    ilGenerator.Emit(OpCodes.Ldarg_0);
    ilGenerator.Emit(OpCodes.Ldarg_2);
    ilGenerator.Emit(OpCodes.Stfld, factoryParamNameField);

    ilGenerator.Emit(OpCodes.Ret);

    // Implement all interface methods
    ImplementInterfaceMethods<TServiceInterface, TInnerService>(
        moduleBuilder,
        typeBuilder,
        typeof(TServiceInterface),
        typeof(TInnerService),
        callbackField,
        factoryParamNameField);

    // Create the type and instantiate it
    var proxyType = typeBuilder.CreateType();
    return (TServiceInterface)Activator.CreateInstance(proxyType, callOnInnerService, factoryParamName);
  }

  private static void ImplementInterfaceMethods<TServiceInterface, TInnerService>(
      ModuleBuilder moduleBuilder,
      TypeBuilder typeBuilder,
      Type interfaceType,
      Type innerServiceType,
      FieldBuilder callbackField,
      FieldBuilder factoryParamNameField) {
    // Get all methods from the interface and its parent interfaces
    var methods = GetAllInterfaceMethods(interfaceType);

    foreach (var interfaceMethod in methods) {
      var interfaceParameters = interfaceMethod.GetParameters();
      var parameterTypes = interfaceParameters.Select(p => p.ParameterType).ToArray();

      // Define the method on our proxy class
      var methodBuilder = typeBuilder.DefineMethod(
          interfaceMethod.Name,
          MethodAttributes.Public | MethodAttributes.Virtual,
          interfaceMethod.ReturnType,
          parameterTypes);

      // Apply generic parameters if the method is generic
      TypeInfo[] genericParams = null;
      if (interfaceMethod.IsGenericMethod) {
        var genericArgs = interfaceMethod.GetGenericArguments();
        var genericParamNames = genericArgs.Select(arg => arg.Name).ToArray();
        genericParams = methodBuilder.DefineGenericParameters(genericParamNames);

        // Copy generic parameter constraints
        for (int i = 0; i < genericArgs.Length; i++) {
          //var genericArg = genericArgs[i];
          //var genericParam = genericParams[i];

          //if (genericArg.GetGenericParameterConstraints().Length > 0) {
          //  genericParam.SetConstraints(genericArg.GetGenericParameterConstraints());
          //}

          //genericParam.SetGenericParameterAttributes(genericArg.GenericParameterAttributes);
        }
      }

      // Look for matching method in the inner service type
      var candidates = innerServiceType.GetMethods()
          .Where(m => string.Equals(m.Name, interfaceMethod.Name, StringComparison.Ordinal))
          .ToList();

      if (candidates.Count == 0) {
        // Generate a method that throws NotImplementedException
        GenerateNotImplementedMethod(methodBuilder, $"No matching method named '{interfaceMethod.Name}' found in {innerServiceType.Name}");
      } else {
        // Find best matching method based on parameter names and types
        var bestMatch = FindBestMatchingMethod(interfaceMethod, candidates);

        if (bestMatch != null) {
          // Generate method that gets factory parameter and maps other parameters by name
          GenerateCallbackAdapterMethod<TInnerService>(
              moduleBuilder,
              methodBuilder,
              interfaceMethod,
              bestMatch,
              callbackField,
              factoryParamNameField,
              genericParams,
              innerServiceType);
        } else {
          // Generate a method that throws InvalidOperationException
          GenerateNotImplementedMethod(methodBuilder,
              $"Found {candidates.Count} methods named '{interfaceMethod.Name}' in {innerServiceType.Name}, " +
              "but none had compatible parameters or return type");
        }
      }

      // If this method is declared on the direct interface, implement it explicitly
      if (interfaceMethod.DeclaringType == interfaceType) {
        typeBuilder.DefineMethodOverride(methodBuilder, interfaceMethod);
      }
    }
  }

  private static void GenerateNotImplementedMethod(MethodBuilder methodBuilder, string message) {
    var il = methodBuilder.GetILGenerator();
    il.Emit(OpCodes.Ldstr, message);
    il.Emit(OpCodes.Newobj, typeof(NotImplementedException).GetConstructor(new[] { typeof(string) }));
    il.Emit(OpCodes.Throw);
  }

  private static void GenerateCallbackAdapterMethod<TInnerService>(
      ModuleBuilder moduleBuilder,
      MethodBuilder methodBuilder,
      MethodInfo interfaceMethod,
      MethodInfo implementationMethod,
      FieldBuilder callbackField,
      FieldBuilder factoryParamNameField,
      TypeInfo[] genericParams,
      Type innerServiceType) {
    var il = methodBuilder.GetILGenerator();
    var interfaceParams = interfaceMethod.GetParameters();
    var implParams = implementationMethod.GetParameters();
    var hasReturn = interfaceMethod.ReturnType != typeof(void);

    // Define local variables
    var factoryParamValueLocal = il.DeclareLocal(typeof(string));
    var foundParamLocal = il.DeclareLocal(typeof(bool));
    var resultLocal = hasReturn ? il.DeclareLocal(interfaceMethod.ReturnType) : null;

    // Define labels
    var notFoundLabel = il.DefineLabel();
    var endParamSearchLabel = il.DefineLabel();

    // Initialize foundParam to false
    il.Emit(OpCodes.Ldc_I4_0);
    il.Emit(OpCodes.Stloc, foundParamLocal);

    // Find parameter with matching name for factory
    for (int i = 0; i < interfaceParams.Length; i++) {
      var param = interfaceParams[i];

      // Skip if parameter type isn't string
      if (param.ParameterType != typeof(string)) {
        continue;
      }

      // Label for parameter name comparison
      var nextParamLabel = il.DefineLabel();

      // Compare parameter name with factory parameter name
      il.Emit(OpCodes.Ldarg_0);
      il.Emit(OpCodes.Ldfld, factoryParamNameField);
      il.Emit(OpCodes.Ldstr, param.Name);
      il.Emit(OpCodes.Call, typeof(string).GetMethod("op_Equality", new[] { typeof(string), typeof(string) }));
      il.Emit(OpCodes.Brfalse, nextParamLabel);

      // If match, store parameter value and set found to true
      il.Emit(OpCodes.Ldarg, i + 1);
      il.Emit(OpCodes.Stloc, factoryParamValueLocal);
      il.Emit(OpCodes.Ldc_I4_1);
      il.Emit(OpCodes.Stloc, foundParamLocal);
      il.Emit(OpCodes.Br, endParamSearchLabel); // Break the loop if found

      il.MarkLabel(nextParamLabel);
    }

    // End of parameter search loop
    il.MarkLabel(endParamSearchLabel);

    // Check if parameter was found
    il.Emit(OpCodes.Ldloc, foundParamLocal);
    il.Emit(OpCodes.Brfalse, notFoundLabel);

    // Create the state type for the callback
    // We'll use a DynamicMethod + closure class since we can't directly create a closure in IL

    // First, store all method parameters in a closure class so our callback can access them
    var closureTypeName = $"Closure_{interfaceMethod.Name}_{Guid.NewGuid()}";
    var closureTypeBuilder = moduleBuilder.DefineType(
        closureTypeName,
        TypeAttributes.NotPublic | TypeAttributes.Sealed | TypeAttributes.Class,
        typeof(object));

    // Add fields to store all parameters and result (for non-void methods)
    var parameterFields = new FieldBuilder[interfaceParams.Length];
    for (int i = 0; i < interfaceParams.Length; i++) {
      var parameter = interfaceParams[i];
      parameterFields[i] = closureTypeBuilder.DefineField(
          $"param{i}_{parameter.Name}",
          parameter.ParameterType,
          FieldAttributes.Public);
    }

    var resultField = hasReturn
        ? closureTypeBuilder.DefineField("result", interfaceMethod.ReturnType, FieldAttributes.Public)
        : null;

    // Define method on the closure type to handle the callback
    var executeMethod = closureTypeBuilder.DefineMethod(
        "Execute",
        MethodAttributes.Public | MethodAttributes.HideBySig,
        typeof(void),
        new[] { typeof(TInnerService) });

    var executeIL = executeMethod.GetILGenerator();

    // Load service instance
    executeIL.Emit(OpCodes.Ldarg_1);

    // Resolve target method accounting for generics
    MethodInfo targetMethod = implementationMethod;
    if (implementationMethod.IsGenericMethod && genericParams != null) {
      var genericArgs = genericParams.Select(p => p.AsType()).ToArray();
      targetMethod = implementationMethod.MakeGenericMethod(genericArgs);
    }

    // Map parameters from interface to implementation method
    foreach (var implParam in implParams) {
      bool parameterMapped = false;

      // Find a matching parameter by name in the interface method
      for (int i = 0; i < interfaceParams.Length; i++) {
        var interfaceParam = interfaceParams[i];

        if (!string.Equals(implParam.Name, interfaceParam.Name, StringComparison.OrdinalIgnoreCase)) {
          continue;
        }

        if (!IsParameterTypeCompatible(implParam.ParameterType, interfaceParam.ParameterType)) {
          continue;
        }

        // Found a match - load the parameter from our closure
        parameterMapped = true;
        executeIL.Emit(OpCodes.Ldarg_0); // this
        executeIL.Emit(OpCodes.Ldfld, parameterFields[i]);

        // Convert if necessary
        if (interfaceParam.ParameterType != implParam.ParameterType) {
          EmitTypeConversion(executeIL, interfaceParam.ParameterType, implParam.ParameterType);
        }

        break;
      }

      // If no match found, use default value
      if (!parameterMapped) {
        EmitDefaultValue(executeIL, implParam.ParameterType);
      }
    }

    // Call the implementation method
    executeIL.Emit(OpCodes.Callvirt, targetMethod);

    // Store result if method returns a value
    if (hasReturn) {
      // Convert if necessary
      if (targetMethod.ReturnType != interfaceMethod.ReturnType) {
        EmitTypeConversion(executeIL, targetMethod.ReturnType, interfaceMethod.ReturnType);
      }

      var tempLocal = executeIL.DeclareLocal(interfaceMethod.ReturnType);
      executeIL.Emit(OpCodes.Stloc, tempLocal); // Store result temporarily
      executeIL.Emit(OpCodes.Ldarg_0); // Load 'this'
      executeIL.Emit(OpCodes.Ldloc, tempLocal); // Load result back
      executeIL.Emit(OpCodes.Stfld, resultField);
    }

    executeIL.Emit(OpCodes.Ret);

    // Create the closure type
    var closureType = closureTypeBuilder.CreateType();

    // Now in our main method, create an instance of the closure class and set up the callback

    // Create the closure instance
    il.Emit(OpCodes.Newobj, closureType.GetConstructor(Type.EmptyTypes));
    var closureLocal = il.DeclareLocal(closureType);
    il.Emit(OpCodes.Stloc, closureLocal);

    // Store each parameter in the closure
    for (int i = 0; i < interfaceParams.Length; i++) {
      il.Emit(OpCodes.Ldloc, closureLocal);
      il.Emit(OpCodes.Ldarg, i + 1);
      il.Emit(OpCodes.Stfld, closureType.GetField(parameterFields[i].Name));
    }

    // Create and invoke the callback
    il.Emit(OpCodes.Ldarg_0);
    il.Emit(OpCodes.Ldfld, callbackField);
    il.Emit(OpCodes.Ldloc, factoryParamValueLocal);

    // Create the delegate for our callback
    var delegateType = typeof(Action<>).MakeGenericType(innerServiceType);

    // Create a delegate from the Execute method
    il.Emit(OpCodes.Ldloc, closureLocal);
    il.Emit(OpCodes.Ldftn, closureType.GetMethod("Execute"));
    il.Emit(OpCodes.Newobj, delegateType.GetConstructor(
        new[] { typeof(object), typeof(IntPtr) }));

    // Invoke the callback
    var actionWithStringAndServiceType = typeof(Action<,>).MakeGenericType(typeof(string), delegateType);
    il.Emit(OpCodes.Callvirt, actionWithStringAndServiceType.GetMethod("Invoke"));

    // Return the result for non-void methods
    if (hasReturn) {
      il.Emit(OpCodes.Ldloc, closureLocal);
      il.Emit(OpCodes.Ldfld, closureType.GetField(resultField.Name));
    }

    il.Emit(OpCodes.Ret);

    // Exception handling for missing factory parameter
    il.MarkLabel(notFoundLabel);
    il.Emit(OpCodes.Ldstr, $"No string parameter with name matching '{factoryParamNameField}' was found in method {interfaceMethod.Name}");
    il.Emit(OpCodes.Newobj, typeof(InvalidOperationException).GetConstructor(new[] { typeof(string) }));
    il.Emit(OpCodes.Throw);
  }

  private static void EmitDefaultValue(ILGenerator il, Type type) {
    if (type == typeof(bool))
      il.Emit(OpCodes.Ldc_I4_0);
    else if (type == typeof(byte) || type == typeof(sbyte) || type == typeof(short) ||
             type == typeof(ushort) || type == typeof(int) || type == typeof(uint) ||
             type == typeof(char))
      il.Emit(OpCodes.Ldc_I4_0);
    else if (type == typeof(long) || type == typeof(ulong))
      il.Emit(OpCodes.Ldc_I8, (long)0);
    else if (type == typeof(float))
      il.Emit(OpCodes.Ldc_R4, (float)0);
    else if (type == typeof(double))
      il.Emit(OpCodes.Ldc_R8, (double)0);
    else if (type.IsValueType) {
      var local = il.DeclareLocal(type);
      il.Emit(OpCodes.Ldloca, local);
      il.Emit(OpCodes.Initobj, type);
      il.Emit(OpCodes.Ldloc, local);
    } else
      il.Emit(OpCodes.Ldnull);
  }

  private static void EmitTypeConversion(ILGenerator il, Type sourceType, Type targetType) {
    // Handle primitive type conversions
    if (sourceType.IsPrimitive && targetType.IsPrimitive) {
      // Numeric conversions
      if (targetType == typeof(byte)) il.Emit(OpCodes.Conv_U1);
      else if (targetType == typeof(sbyte)) il.Emit(OpCodes.Conv_I1);
      else if (targetType == typeof(short)) il.Emit(OpCodes.Conv_I2);
      else if (targetType == typeof(ushort)) il.Emit(OpCodes.Conv_U2);
      else if (targetType == typeof(int)) il.Emit(OpCodes.Conv_I4);
      else if (targetType == typeof(uint)) il.Emit(OpCodes.Conv_U4);
      else if (targetType == typeof(long)) il.Emit(OpCodes.Conv_I8);
      else if (targetType == typeof(ulong)) il.Emit(OpCodes.Conv_U8);
      else if (targetType == typeof(float)) il.Emit(OpCodes.Conv_R4);
      else if (targetType == typeof(double)) il.Emit(OpCodes.Conv_R8);
      else if (targetType == typeof(char)) il.Emit(OpCodes.Conv_U2);
      else if (targetType == typeof(bool)) il.Emit(OpCodes.Conv_I4);
    }
    // Handle nullable conversions
    else if (IsNullableType(targetType) && Nullable.GetUnderlyingType(targetType) == sourceType) {
      // Convert non-nullable to nullable
      var method = typeof(Nullable<>).MakeGenericType(sourceType).GetConstructor(new[] { sourceType });
      il.Emit(OpCodes.Newobj, method);
    } else if (IsNullableType(sourceType) && Nullable.GetUnderlyingType(sourceType) == targetType) {
      // Convert nullable to non-nullable (Value property)
      var property = typeof(Nullable<>).MakeGenericType(targetType).GetProperty("Value");
      il.Emit(OpCodes.Callvirt, property.GetGetMethod());
    }
      // Try to find a conversion operator or method
      else {
      var convertMethod = FindConversionMethod(sourceType, targetType);
      if (convertMethod != null) {
        il.Emit(OpCodes.Call, convertMethod);
      }
    }
  }

  private static MethodInfo FindConversionMethod(Type sourceType, Type targetType) {
    // Look for explicit conversion operator in source type
    var explicitOperator = sourceType.GetMethods(BindingFlags.Public | BindingFlags.Static)
        .FirstOrDefault(m =>
            (m.Name == "op_Explicit" || m.Name == "op_Implicit") &&
            m.ReturnType == targetType &&
            m.GetParameters().Length == 1 &&
            m.GetParameters()[0].ParameterType == sourceType);

    if (explicitOperator != null)
      return explicitOperator;

    // Look for explicit conversion operator in target type
    explicitOperator = targetType.GetMethods(BindingFlags.Public | BindingFlags.Static)
        .FirstOrDefault(m =>
            (m.Name == "op_Explicit" || m.Name == "op_Implicit") &&
            m.ReturnType == targetType &&
            m.GetParameters().Length == 1 &&
            m.GetParameters()[0].ParameterType == sourceType);

    if (explicitOperator != null)
      return explicitOperator;

    // Look for Convert.ToXXX method
    var convertMethod = typeof(Convert).GetMethods(BindingFlags.Public | BindingFlags.Static)
        .FirstOrDefault(m =>
            m.Name == $"To{targetType.Name}" &&
            m.GetParameters().Length == 1 &&
            m.GetParameters()[0].ParameterType.IsAssignableFrom(sourceType));

    return convertMethod;
  }

  private static bool IsNullableType(Type type) {
    return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>);
  }

  private static bool IsParameterTypeCompatible(Type targetType, Type sourceType) {
    // Direct assignability
    if (targetType.IsAssignableFrom(sourceType))
      return true;

    // Nullable compatibility
    if (IsNullableType(targetType) && Nullable.GetUnderlyingType(targetType) == sourceType)
      return true;

    if (IsNullableType(sourceType) && Nullable.GetUnderlyingType(sourceType) == targetType)
      return true;

    // Primitive type compatibility
    if (sourceType.IsPrimitive && targetType.IsPrimitive) {
      // Allow numeric conversions
      var numericTypes = new[] {
                typeof(byte), typeof(sbyte), typeof(short), typeof(ushort),
                typeof(int), typeof(uint), typeof(long), typeof(ulong),
                typeof(float), typeof(double)
            };

      return numericTypes.Contains(sourceType) && numericTypes.Contains(targetType);
    }

    // Check for conversion operators
    var hasConversion = FindConversionMethod(sourceType, targetType) != null;
    return hasConversion;
  }

  private static MethodInfo FindBestMatchingMethod(MethodInfo interfaceMethod, IEnumerable<MethodInfo> candidates) {
    var interfaceParams = interfaceMethod.GetParameters();

    // Filter candidates by return type compatibility
    candidates = candidates.Where(m =>
        m.ReturnType == interfaceMethod.ReturnType ||
        (m.ReturnType != typeof(void) && interfaceMethod.ReturnType != typeof(void) &&
         IsParameterTypeCompatible(interfaceMethod.ReturnType, m.ReturnType)))
        .ToList();

    // Calculate match score for each candidate
    var scoredCandidates = candidates.Select(candidate => {
      int score = 0;
      var candidateParams = candidate.GetParameters();

      // Score based on matching parameter names and types
      foreach (var candidateParam in candidateParams) {
        foreach (var ifaceParam in interfaceParams) {
          if (string.Equals(candidateParam.Name, ifaceParam.Name, StringComparison.OrdinalIgnoreCase)) {
            // Higher score for exact type match, lower for compatible
            if (candidateParam.ParameterType == ifaceParam.ParameterType)
              score += 10;
            else if (IsParameterTypeCompatible(candidateParam.ParameterType, ifaceParam.ParameterType))
              score += 5;
          }
        }
      }

      // Bonus for matching return type
      if (candidate.ReturnType == interfaceMethod.ReturnType)
        score += 20;

      // Bonus for similar parameter count
      score -= Math.Abs(candidateParams.Length - interfaceParams.Length) * 2;

      return new { Method = candidate, Score = score };
    })
    .OrderByDescending(x => x.Score)
    .ToList();

    // Return the best candidate if it has a positive score
    var best = scoredCandidates.FirstOrDefault();
    return (best != null && best.Score > 0) ? best.Method : null;
  }

  private static IEnumerable<MethodInfo> GetAllInterfaceMethods(Type interfaceType) {
    var methods = new HashSet<MethodInfo>(interfaceType.GetMethods());

    // Include methods from parent interfaces
    foreach (var parentInterface in interfaceType.GetInterfaces()) {
      foreach (var method in GetAllInterfaceMethods(parentInterface)) {
        methods.Add(method);
      }
    }

    return methods;
  }
}

// Example usage:
/*
public interface IUserService
{
    User GetUser(int userId, string tenantId);
    List<Order> GetOrders(string tenantId, DateTime since);
}

public class LegacyCustomerService
{
    public Customer GetUser(string tenantId, int userId) 
    {
        // Different parameter order with matching parameter names
        return new Customer { Id = userId, TenantId = tenantId };
    }
    
    public IEnumerable<Purchase> GetOrders(string tenantId, DateTime startDate)
    {
        // Different parameter names but compatible types
        return new List<Purchase>();
    }
}

// Create the callback to handle service operations
Action<string, Action<LegacyCustomerService>> serviceCallback = (tenantId, action) => {
    // Get or create the service instance for this tenant
    var service = new LegacyCustomerService(tenantId);
    
    // Execute the callback with the service instance
    action(service);
};

// Create callback adapter proxy
IUserService proxy = ServiceProxyFactory.CreateCallbackAdapter<IUserService, LegacyCustomerService>(
    serviceCallback, 
    "tenantId"
);

// Use the proxy with interface types
User user = proxy.GetUser(123, "tenant-abc");  // Will extract "tenant-abc" and pass to callback
List<Order> orders = proxy.GetOrders("tenant-xyz", DateTime.Now.AddDays(-30));  // Will extract "tenant-xyz"
*/