import { createRouter, createWebHistory } from "vue-router";
import RegisterPage from "../pages/RegisterForm.vue";
import MainPage from "../pages/MainPage.vue";

const routes = [
  {
    path: "/",           // مسیر صفحه اصلی
    name: "Home",
    component: MainPage
  },
  {
    path: "/register",   // مسیر ثبت‌نام
    name: "Register",
    component: RegisterPage
  },
  // بعداً می‌توان مسیر ورود /login و صفحات دیگر را اضافه کرد
];

const router = createRouter({
  history: createWebHistory(),
  routes
});

export default router;
