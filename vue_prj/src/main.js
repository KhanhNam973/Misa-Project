import { createApp } from 'vue'
import App from './App.vue'
import router from './router'
import './assets/css/common.css'
import './assets/css/icon.css'
import './assets/css/style.css'
import './assets/css/popup.css'
import './assets/css/toast.css'
import './assets/css/sidebar.css'
import './assets/css/avatar.css'

const app = createApp(App)

app.use(router)

app.mount('#app')
