import { fileURLToPath, URL } from 'node:url'

import { defineConfig } from 'vite'
import vue from '@vitejs/plugin-vue'

import vueDevTools from 'vite-plugin-vue-devtools'
import Components from 'unplugin-vue-components/vite'
import AutoImport from 'unplugin-auto-import/vite'
import { PrimeVueResolver } from '@primevue/auto-import-resolver'
// https://vite.dev/config/
export default defineConfig({
  plugins: [
    vue(),
    vueDevTools(),
    AutoImport({
      resolvers: [PrimeVueResolver()],
    }),
    Components({
      resolvers: [PrimeVueResolver()],
    }),
  ],
  resolve: {
    alias: {
      '@': fileURLToPath(new URL('./src', import.meta.url)),
    },
  },
  // Source - https://stackoverflow.com/a
  // Posted by JoeH
  // Retrieved 2025-12-14, License - CC BY-SA 4.0

  build: {
    /** If you set esmExternals to true, this plugins assumes that 
     all external dependencies are ES modules */

    commonjsOptions: {
      esmExternals: true,
    },
  },
})
