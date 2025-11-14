import { createRouter, createWebHistory } from "vue-router";
import { ref } from "vue";

export const isLoading = ref(false); // کنترل وضعیت لودر جهانی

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
  {
    path: "/companypage",
    name: "Company",
    component: () => import("../pages/CompanyDashboard.vue"),
    meta: { requiresAuth: true }
  },
  {
    path: "/editcompanyinfopage",
    name: "EditCompanyInfo",
    component: () => import("../pages/EditCompanyInfo.vue"),
    meta: { requiresAuth: true }
  },
  {
    path: '/edit-jobpost/:id',
    name: 'EditJobPost',
    component: () => import('../pages/EditJobPost.vue'),
    meta: { requiresAuth: true }
  },
  {
    path: "/createjobpost",
    name: "CreateJobPost",
    component: () => import("../pages/CreateJobPost.vue"),
    meta: { requiresAuth: true } // فقط شرکت لاگین کرده
  }
];

const router = createRouter({
  history: createWebHistory(),
  routes
});

// 🎬 کنترل لودر و اعتبارسنجی توکن قبل از هر تغییر مسیر
router.beforeEach(async (to, from, next) => {
  isLoading.value = true;

  if (to.meta.requiresAuth) {
    try {
      const response = await fetch("https://localhost:7261/api/auth/checktoken", {
        credentials: "include"
      });

      if (response.ok) {
        next(); // توکن معتبره
      } else {
        next("/"); // توکن نامعتبر → هدایت به صفحه اصلی
      }
    } catch {
      next("/");
    }
  } else {
    next();
  }
});

router.afterEach(() => {
  // کمی تأخیر برای تجربه طبیعی‌تر نمایش لودر
  setTimeout(() => {
    isLoading.value = false;
  }, 400);
});

export default router;
