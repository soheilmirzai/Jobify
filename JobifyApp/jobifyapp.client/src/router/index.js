import { createRouter, createWebHistory } from "vue-router";
import RegisterPage from "../pages/RegisterForm.vue";
import MainPage from "../pages/MainPage.vue";
import CompanyPage from "../pages/CompanyDashboard.vue";

const routes = [
  { path: "/", name: "Home", component: MainPage },
  { path: "/register", name: "Register", component: RegisterPage },
  {
    path: "/companypage",
    name: "Company",
    component: CompanyPage,
    meta: { requiresAuth: true } // علامت‌گذاری صفحه برای احراز هویت
  },
];

const router = createRouter({
  history: createWebHistory(),
  routes
});

// گارد سراسری
router.beforeEach(async (to, from, next) => {
  if (to.meta.requiresAuth) {
    try {
      // درخواست به بک‌اند برای بررسی اعتبار توکن
      const response = await fetch("https://localhost:7261/api/auth/checktoken", {
        credentials: "include" // شامل کوکی HttpOnly
      });
      if (response.ok) {
        next(); // توکن معتبر است، اجازه ورود
      } else {
        next("/"); // توکن نامعتبر، بازگشت به صفحه اصلی
      }
    } catch (error) {
      next("/"); // خطا در بررسی توکن، بازگشت
    }
  } else {
    next(); // صفحه نیاز به auth ندارد
  }
});

export default router;
