// U-Shell module bundle of the demo module 'showcase' (canonical UniversalBFF module layout):
//   dist/module.json   <- module description (source: src/module.json)
//   dist/ui/**         <- federated widgets (remoteEntry.js + chunks)
// The .NET project 'dotnet/src/DemoApp.ComponentsShowcase' embeds both and registers them.
//
// Development with hot reload: 'npm start' (port 3002) and start the shell with
//   webpack serve ... --env moduleDev=showcase@http://localhost:3002
const path = require("path");
const ModuleFederationPlugin = require("webpack/lib/container/ModuleFederationPlugin");
const CopyWebpackPlugin = require("copy-webpack-plugin");
const { dependencies, ushellCommonComponents } = require("./package.json");

module.exports = (env, argv) => {
  const isDevServer = !!process.env.WEBPACK_SERVE;

  return {
    // the bundle has no page of its own - it only exposes widgets to the shell
    entry: {},

    output: {
      path: path.resolve(__dirname, "dist/ui"),
      // replaced by UniversalBFF with the mount url of the embedded files ('/showcase/ui/');
      // the dev server is reached through the shell's proxy, so 'auto' resolves it from remoteEntry.js
      publicPath: isDevServer ? "auto" : "_PUBLIC_PATH_",
      clean: true,
    },

    resolve: {
      extensions: [".js", ".jsx", ".ts", ".tsx"],
    },

    devServer: {
      port: 3002,
      headers: { "Access-Control-Allow-Origin": "*" },
      hot: false,
      client: false,
    },

    module: {
      rules: [
        {
          test: /\.tsx?$/,
          exclude: /node_modules/,
          loader: "ts-loader",
          // type checking: 'npm run typecheck' (needs the sibling repository UShell.CommonComponents.JS)
          options: { transpileOnly: true },
        },
        { test: /\.css$/i, use: ["style-loader", "css-loader", "postcss-loader"] },
      ],
    },

    plugins: [
      new ModuleFederationPlugin({
        // the 'scope' in the widgetClass of the module.json - unique per module
        name: "demoShowcase",
        filename: "remoteEntry.js",
        exposes: {
          "./ShowcaseWidget": "./src/widgets/ShowcaseWidget.tsx",
        },
        shared: {
          react: { singleton: true, requiredVersion: dependencies["react"] },
          "react-dom": { singleton: true, requiredVersion: dependencies["react-dom"] },
          // always provided by the shell: the showcase shows exactly the components the shell runs with
          "ushell-common-components": {
            singleton: true,
            requiredVersion: ushellCommonComponents.requiredVersion,
            import: false,
          },
          "ushell-modulebase": {
            singleton: true,
            requiredVersion: dependencies["ushell-modulebase"],
            import: false,
          },
        },
      }),

      new CopyWebpackPlugin({
        patterns: [{ from: "src/module.json", to: path.resolve(__dirname, "dist/module.json") }],
      }),
    ],
  };
};
