import { createApp } from 'vue'
import App from './App.vue'
// CSS اصلی Bootstrap
import 'bootstrap/dist/css/bootstrap.min.css'

// JS Bootstrap (اختیاری، برای Modal, Dropdown, Tooltip و غیره)
import 'bootstrap/dist/js/bootstrap.bundle.min.js'
import './assets/main.css'
import Toast from "vue-toastification";
import router from "./router";

import "vue-toastification/dist/index.css";

// ابتدا اپلیکیشن را ایجاد می‌کنیم
const app = createApp(App);

// سپس پلاگین‌ها و router را اضافه می‌کنیم
app.use(router);
app.use(Toast, { position: "top-right", timeout: 3000 });

// در نهایت mount می‌کنیم
app.mount('#app');
