using System;
using System.Reflection;
using System.Reflection.Emit;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

public static class ServiceProxyFactory {
  /// <summary>
  /// Creates a comprehensive adapter proxy that combines all features:
  /// 1. Adapts between TServiceInterface and TInnerService (different types)
  /// 2. Uses a factory that accepts a parameter extracted from interface method calls
  /// 3. Maps parameters by name between interface and implementation methods
  /// </summary>
  /// <typeparam name="TServiceInterface">The service interface to implement</typeparam>
  /// <typeparam name="TInnerService">The inner service type to delegate to</typeparam>
  /// <typeparam name="TParam">The type of the parameter to extract for the factory</typeparam>
  /// <param name="innerServiceFactory">Factory function that creates inner service instances</param>
  /// <param name="factoryParamName">Name of the parameter to extract from interface methods for the factory</param>
  /// <returns>A proxy instance implementing TServiceInterface</returns>
  public static TServiceInterface CreateAdvancedProxy<TServiceInterface, TInnerService, TParam>(
      Func<TParam, TInnerService> innerServiceFactory,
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
        $"AdvancedProxy_{typeof(TServiceInterface).Name}_{typeof(TInnerService).Name}_{Guid.NewGuid()}",
        TypeAttributes.Public | TypeAttributes.Class,
        typeof(object),
        new[] { typeof(TServiceInterface) });

    // Define field to hold the factory
    var factoryField = typeBuilder.DefineField(
        "_factory",
        typeof(Func<TParam, TInnerService>),
        FieldAttributes.Private | FieldAttributes.InitOnly);

    // Define field to store the factory parameter name
    var factoryParamNameField = typeBuilder.DefineField(
        "_factoryParamName",
        typeof(string),
        FieldAttributes.Private | FieldAttributes.InitOnly);

    // Add a cache field for method infos to improve performance
    var methodCacheField = typeBuilder.DefineField(
        "_methodCache",
        typeof(Dictionary<string, MethodInfo>),
        FieldAttributes.Private | FieldAttributes.InitOnly);

    // Define constructor
    var constructorBuilder = typeBuilder.DefineConstructor(
        MethodAttributes.Public,
        CallingConventions.Standard,
        new[] { typeof(Func<TParam, TInnerService>), typeof(string) });

    var ilGenerator = constructorBuilder.GetILGenerator();
    ilGenerator.Emit(OpCodes.Ldarg_0);
    ilGenerator.Emit(OpCodes.Call, typeof(object).GetConstructor(Type.EmptyTypes));

    // Store factory
    ilGenerator.Emit(OpCodes.Ldarg_0);
    ilGenerator.Emit(OpCodes.Ldarg_1);
    ilGenerator.Emit(OpCodes.Stfld, factoryField);

    // Store factory parameter name
    ilGenerator.Emit(OpCodes.Ldarg_0);
    ilGenerator.Emit(OpCodes.Ldarg_2);
    ilGenerator.Emit(OpCodes.Stfld, factoryParamNameField);

    // Initialize method cache
    ilGenerator.Emit(OpCodes.Ldarg_0);
    ilGenerator.Emit(OpCodes.Newobj, typeof(Dictionary<string, MethodInfo>).GetConstructor(Type.EmptyTypes));
    ilGenerator.Emit(OpCodes.Stfld, methodCacheField);

    ilGenerator.Emit(OpCodes.Ret);

    // Implement all interface methods
    ImplementInterfaceMethods<TServiceInterface, TInnerService, TParam>(
        typeBuilder,
        typeof(TServiceInterface),
        typeof(TInnerService),
        factoryField,
        factoryParamNameField,
        methodCacheField);

    // Create the type and instantiate it
    var proxyType = typeBuilder.CreateType();
    return (TServiceInterface)Activator.CreateInstance(proxyType, innerServiceFactory, factoryParamName);
  }

  private static void ImplementInterfaceMethods<TServiceInterface, TInnerService, TParam>(
      TypeBuilder typeBuilder,
      Type interfaceType,
      Type innerServiceType,
      FieldBuilder factoryField,
      FieldBuilder factoryParamNameField,
      FieldBuilder methodCacheField) {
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
          GenerateAdvancedAdapterMethod<TServiceInterface, TInnerService, TParam>(
              methodBuilder,
              interfaceMethod,
              bestMatch,
              factoryField,
              factoryParamNameField,
              methodCacheField,
              genericParams);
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

  private static void GenerateAdvancedAdapterMethod<TServiceInterface, TInnerService, TParam>(
      MethodBuilder methodBuilder,
      MethodInfo interfaceMethod,
      MethodInfo implementationMethod,
      FieldBuilder factoryField,
      FieldBuilder factoryParamNameField,
      FieldBuilder methodCacheField,
      TypeInfo[] genericParams) {
    var il = methodBuilder.GetILGenerator();
    var interfaceParams = interfaceMethod.GetParameters();
    var implParams = implementationMethod.GetParameters();

    // Declare local variables
    var factoryParamLocal = il.DeclareLocal(typeof(TParam));
    var innerServiceLocal = il.DeclareLocal(implementationMethod.DeclaringType);
    var foundParamLocal = il.DeclareLocal(typeof(bool));

    // Define labels
    var notFoundLabel = il.DefineLabel();
    var endParamSearchLabel = il.DefineLabel();
    var nullCheckPassedLabel = il.DefineLabel();

    // Initialize foundParam to false
    il.Emit(OpCodes.Ldc_I4_0);
    il.Emit(OpCodes.Stloc, foundParamLocal);

    // Get the factory parameter name
    il.Emit(OpCodes.Ldarg_0);
    il.Emit(OpCodes.Ldfld, factoryParamNameField);

    // Find parameter with matching name for factory
    for (int i = 0; i < interfaceParams.Length; i++) {
      var param = interfaceParams[i];

      // Skip if parameter type doesn't match TParam or is by reference
      if (param.ParameterType != typeof(TParam) || param.ParameterType.IsByRef) {
        continue;
      }

      // Label for parameter name comparison
      var nextParamLabel = il.DefineLabel();

      // Compare parameter name with factory parameter name
      il.Emit(OpCodes.Ldstr, param.Name);
      il.Emit(OpCodes.Call, typeof(string).GetMethod("op_Equality", new[] { typeof(string), typeof(string) }));
      il.Emit(OpCodes.Brfalse, nextParamLabel);

      // If match, store parameter value and set found to true
      il.Emit(OpCodes.Ldarg, i + 1);
      il.Emit(OpCodes.Stloc, factoryParamLocal);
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

    // Create inner service using factory and factory parameter
    il.Emit(OpCodes.Ldarg_0);
    il.Emit(OpCodes.Ldfld, factoryField);
    il.Emit(OpCodes.Ldloc, factoryParamLocal);
    il.Emit(OpCodes.Callvirt, typeof(Func<TParam, TInnerService>).GetMethod("Invoke"));
    il.Emit(OpCodes.Stloc, innerServiceLocal);

    // Check if inner service is null
    il.Emit(OpCodes.Ldloc, innerServiceLocal);
    il.Emit(OpCodes.Brtrue, nullCheckPassedLabel);
    il.Emit(OpCodes.Ldstr, "Inner service factory returned null");
    il.Emit(OpCodes.Newobj, typeof(InvalidOperationException).GetConstructor(new[] { typeof(string) }));
    il.Emit(OpCodes.Throw);

    // Continue if inner service is not null
    il.MarkLabel(nullCheckPassedLabel);

    // Start with the target method
    il.Emit(OpCodes.Ldloc, innerServiceLocal);

    // Get or resolve implementation method (handle generic methods)
    MethodInfo actualMethod = implementationMethod;
    if (implementationMethod.IsGenericMethod && genericParams != null) {
      var genericArgs = genericParams.Select(p => p.AsType()).ToArray();
      actualMethod = implementationMethod.MakeGenericMethod(genericArgs);
    }

    // Map and load parameters for the implementation method
    foreach (var implParam in implParams) {
      bool parameterMapped = false;

      // Find matching parameter by name in interface method
      for (int i = 0; i < interfaceParams.Length; i++) {
        var ifaceParam = interfaceParams[i];

        // Skip if parameter names don't match
        if (!string.Equals(implParam.Name, ifaceParam.Name, StringComparison.OrdinalIgnoreCase)) {
          continue;
        }

        // Skip if types are incompatible
        if (!IsParameterTypeCompatible(implParam.ParameterType, ifaceParam.ParameterType)) {
          continue;
        }

        // Found a match
        parameterMapped = true;

        // Load interface parameter
        il.Emit(OpCodes.Ldarg, i + 1);

        // Convert if necessary
        if (ifaceParam.ParameterType != implParam.ParameterType) {
          EmitTypeConversion(il, ifaceParam.ParameterType, implParam.ParameterType);
        }

        break;
      }

      // If no parameter was mapped, use default value
      if (!parameterMapped) {
        EmitDefaultValue(il, implParam.ParameterType);
      }
    }

    // Call the implementation method
    il.Emit(OpCodes.Callvirt, actualMethod);

    // Convert return value if needed
    if (actualMethod.ReturnType != interfaceMethod.ReturnType &&
        interfaceMethod.ReturnType != typeof(void) &&
        actualMethod.ReturnType != typeof(void)) {
      EmitTypeConversion(il, actualMethod.ReturnType, interfaceMethod.ReturnType);
    }

    il.Emit(OpCodes.Ret);

    // Exception handling for missing factory parameter
    il.MarkLabel(notFoundLabel);
    il.Emit(OpCodes.Ldstr, $"No parameter of type {typeof(TParam).Name} with name matching factory parameter name was found in method {interfaceMethod.Name}");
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

// Create factory for inner service that needs tenantId
Func<string, LegacyCustomerService> factory = (tenantId) => new LegacyCustomerService(tenantId);

// Create advanced adapter proxy that extracts tenantId parameter and maps method parameters by name
IUserService proxy = ServiceProxyFactory.CreateAdvancedProxy<IUserService, LegacyCustomerService, string>(factory, "tenantId");

// Use the proxy with interface types
User user = proxy.GetUser(123, "tenant-abc");  // Will use "tenant-abc" to create service, then map parameters by name
List<Order> orders = proxy.GetOrders("tenant-xyz", DateTime.Now.AddDays(-30));  // Will use "tenant-xyz" to create service
*/