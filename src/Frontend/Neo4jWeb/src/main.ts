import './assets/main.css'

import { createApp } from 'vue'
import App from './App.vue'
import router from './router/router.ts'
import PrimeVue from 'primevue/config'
import Aura from '@primeuix/themes/aura'
import 'primeicons/primeicons.css'
import {
  NeoGraphElementsService,
  NeoGraphElementsServiceKey,
} from './service/NeoGraphElementsService.ts'

createApp(App)
  .use(PrimeVue, {
    // Default theme configuration
    theme: {
      preset: Aura,
      options: {
        prefix: 'p',
        darkModeSelector: 'system',
        cssLayer: false,
      },
    },
  })
  .use(router)
  .provide(NeoGraphElementsServiceKey, new NeoGraphElementsService())
  .mount('#app')
