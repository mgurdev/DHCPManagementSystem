/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    './Pages/**/*.{cshtml,razor,html}',
    './Views/**/*.{cshtml,razor,html}',
    './wwwroot/js/**/*.js',
    './wwwroot/**/*.html'
  ],
  theme: {
    extend: {
      colors: {
        primary: {
          50: '#eff6ff',
          500: '#3b82f6',  // Main brand color
          600: '#2563eb',
          700: '#1d4ed8',
        },
        success: '#10b981',
        warning: '#f59e0b',
        danger: '#ef4444',
        info: '#06b6d4',
      }
    },
  },
  plugins: [],
};
