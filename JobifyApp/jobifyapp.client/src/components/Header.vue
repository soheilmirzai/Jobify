<template>
  <header class="header">
    <nav class="navbar navbar-expand-lg navbar-dark">
      <div class="container">
        <a class="navbar-brand" href="#">
          <i class="bi bi-briefcase-fill me-2"></i> کارجویان
        </a>
        <div class="header-buttons">
          <template v-if="isLoggedIn">
            <button class="btn-logout" @click="logout">
              <i class="bi bi-box-arrow-right me-1"></i> خروج
            </button>
          </template>
          <template v-else>
            <router-link to="/register" class="btn-register">
              <i class="bi bi-person-plus me-1"></i> ثبت‌نام
            </router-link>
          </template>
        </div>
      </div>
    </nav>
  </header>
</template>

<script>
  import { isLoggedIn } from "../store/auth";
  import api from "../api/axios";
  import { useRouter } from "vue-router";
  import { useToast } from "vue-toastification";

  export default {
    setup() {
      const router = useRouter();
      const toast = useToast();

      const logout = async () => {
        try {
          await api.post("/auth/logout", {}, { withCredentials: true });
          isLoggedIn.value = false;
          localStorage.setItem("isLoggedIn", "false"); // وضعیت لاگین را در localStorage ذخیره می‌کنیم
          toast.success("خروج با موفقیت انجام شد");
          router.push("/");
        } catch {
          toast.error("خطا در خروج از حساب");
        }
      };

      return { isLoggedIn, logout };
    }
  };
</script>

<style scoped>
  .btn-logout {
    background-color: #e74c3c;
    border: none;
    color: white;
    padding: 6px 12px;
    border-radius: 5px;
    cursor: pointer;
    font-weight: 500;
    display: flex;
    align-items: center;
    gap: 4px;
  }

    .btn-logout:hover {
      background-color: #c0392b;
    }
</style>
