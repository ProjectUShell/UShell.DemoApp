/**
 * Only the layout utilities of the showcase pages themselves. The components and their theme
 * (colors, dark mode) come with ushell-common-components from the shell.
 * @type {import('tailwindcss').Config}
 */
module.exports = {
  darkMode: "class",
  content: ["./src/**/*.{ts,tsx}"],
  corePlugins: {
    // the shell already applies its base styles - a second preflight would reset them
    preflight: false,
  },
  theme: {
    extend: {},
  },
  plugins: [],
};
