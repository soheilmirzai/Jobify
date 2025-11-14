import { createRouter, createWebHistory } from "vue-router";
import { ref } from "vue";

export const isLoading = ref(false); // کنترل لودر جهانی

// مسیرهای مختلف با تنظیمات رول‌های خاص
const routes = [
  {
    path: "/",
    name: "Home",
    component: () => import("../pages/MainPage.vue")
  },
  {
    path: "/register",
    name: "Register",
    component: () => import("../pages/RegisterForm.vue")
  },

  // ---------------------- شرکت ----------------------
  {
    path: "/companypage",
    name: "Company",
    component: () => import("../pages/CompanyDashboard.vue"),
    meta: { roles: ["CompanyUser"] }  // فقط کاربران با این نقش
  },
  {
    path: "/editcompanyinfopage",
    name: "EditCompanyInfo",
    component: () => import("../pages/EditCompanyInfo.vue"),
    meta: { roles: ["CompanyUser"] }
  },
  {
    path: "/createjobpost",
    name: "CreateJobPost",
    component: () => import("../pages/CreateJobPost.vue"),
    meta: { roles: ["CompanyUser"] }
  },
  {
    path: "/edit-jobpost/:id",
    name: "EditJobPost",
    component: () => import("../pages/EditJobPost.vue"),
    meta: { roles: ["CompanyUser"] }
  },

  // ---------------------- ادمین ----------------------
  {
    path: "/adminpage",
    name: "AdminDashboard",
    component: () => import("../pages/AdminDashboard.vue"),
    meta: { roles: ["Admin"] }  // فقط ادمین‌ها
  }
];

// ساخت Router
const router = createRouter({
  history: createWebHistory(),
  routes
});

// =============================================================
// 🎬 کنترل لودر + چک توکن برای مسیرهای محدود به رول خاص
// =============================================================
router.beforeEach(async (to, from, next) => {
  isLoading.value = true;

  // بررسی مسیرهایی که نیاز به تایید نقش دارند
  if (to.meta.roles && to.meta.roles.length > 0) {
    try {
      const response = await fetch("https://localhost:7261/api/auth/checktoken", {
        credentials: "include"  // اطمینان از ارسال کوکی‌ها
      });

      if (!response.ok) return next("/"); // اگر توکن معتبر نیست، کاربر به صفحه اصلی هدایت می‌شود

      const data = await response.json(); // دریافت نقش کاربر از سرور
      const userRole = data.role;

      // بررسی اینکه آیا رول کاربر در آرایه مجاز موجود است
      if (to.meta.roles.includes(userRole)) {
        return next(); // ادامه به مسیر مورد نظر
      } else {
        return next("/"); // دسترسی به مسیر مجاز نیست، هدایت به صفحه اصلی
      }
    } catch {
      return next("/"); // خطا در درخواست یا اعتبارسنجی توکن، هدایت به صفحه اصلی
    }
  }

  next(); // ادامه به مسیر
});

router.afterEach(() => {
  setTimeout(() => {
    isLoading.value = false; // پایان لودر پس از انتقال
  }, 400);
});

export default router;
