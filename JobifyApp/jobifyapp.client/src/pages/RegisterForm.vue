<template>
  <main class="auth-container">
    <!-- Floating Elements -->
    <div class="floating-element floating-1"></div>
    <div class="floating-element floating-2"></div>
    <div class="floating-element floating-3"></div>

    <!-- Auth Card -->
    <div class="auth-card fade-in">
      <!-- Header -->
      <div class="auth-header">
        <div class="logo">
          <div class="logo-icon">
            <i class="bi bi-briefcase-fill"></i>
          </div>
        </div>
        <h1 class="auth-title">{{ showLogin ? "ورود به حساب" : "ثبت‌نام" }}</h1>
        <p class="auth-subtitle">
          {{ showLogin ? "برای دسترسی به پنل خود وارد شوید" : "برای دسترسی به پنل شرکت خود ثبت‌نام کنید" }}
        </p>
      </div>

      <!-- Body -->
      <div class="auth-body">
        <!-- Tabs -->
        <div class="auth-tabs">
          <div class="auth-tab"
               :class="{ active: showLogin }"
               @click="showLogin = true">
            ورود
          </div>
          <div class="auth-tab"
               :class="{ active: !showLogin }"
               @click="showLogin = false">
            ثبت‌نام
          </div>
        </div>

        <!-- Login Form -->
        <form v-if="showLogin" class="auth-form">
          <div class="form-group">
            <label for="loginEmail" class="form-label">ایمیل</label>
            <div class="input-group">
              <i class="bi bi-envelope input-icon"></i>
              <input type="email"
                     class="form-control"
                     id="loginEmail"
                     placeholder="example@company.com" />
            </div>
          </div>

          <div class="form-group">
            <label for="loginPassword" class="form-label">رمز عبور</label>
            <div class="input-group">
              <i class="bi bi-lock input-icon"></i>
              <input :type="loginPasswordType"
                     class="form-control"
                     id="loginPassword"
                     placeholder="رمز عبور خود را وارد کنید" />
              <button type="button"
                      class="password-toggle"
                      @click="togglePassword('login')">
                <i class="bi" :class="loginPasswordType === 'password' ? 'bi-eye' : 'bi-eye-slash'"></i>
              </button>
            </div>
          </div>

          <div class="form-options">
            <div class="checkbox-container">
              <input type="checkbox" id="rememberMe" />
              <label for="rememberMe">مرا به خاطر بسپار</label>
            </div>
            <a href="#" class="forgot-link">فراموشی رمز عبور؟</a>
          </div>

          <button type="button" class="btn-primary">
            <i class="bi bi-box-arrow-in-left me-2"></i>
            ورود به حساب
          </button>

          <div class="divider">
            <span class="divider-text">یا با</span>
          </div>

          <div class="social-login">
            <button type="button" class="social-btn google-btn">
              <i class="bi bi-google"></i> گوگل
            </button>
            <button type="button" class="social-btn linkedin-btn">
              <i class="bi bi-linkedin"></i> لینکدین
            </button>
          </div>
        </form>

        <!-- Register Form -->
        <form v-else class="auth-form" @submit.prevent="submitRegister">
          <div class="form-group">
            <label for="companyName" class="form-label">نام شرکت یا سازمان</label>
            <div class="input-group">
              <i class="bi bi-building input-icon"></i>
              <input v-model="companyName"
                     type="text"
                     class="form-control"
                     id="companyName"
                     placeholder="نام کامل شرکت یا سازمان"
                     required />
            </div>
          </div>

          <div class="form-group">
            <label for="registerEmail" class="form-label">ایمیل</label>
            <div class="input-group">
              <i class="bi bi-envelope input-icon"></i>
              <input v-model="email"
                     type="email"
                     class="form-control"
                     id="registerEmail"
                     placeholder="example@company.com"
                     required />
            </div>
          </div>

          <div class="form-group">
            <label for="registerPassword" class="form-label">رمز عبور</label>
            <div class="input-group">
              <i class="bi bi-lock input-icon"></i>
              <input v-model="password"
                     :type="registerPasswordType"
                     class="form-control"
                     id="registerPassword"
                     placeholder="رمز عبور خود را انتخاب کنید"
                     required />
              <button type="button"
                      class="password-toggle"
                      @click="togglePassword('register')">
                <i class="bi" :class="registerPasswordType === 'password' ? 'bi-eye' : 'bi-eye-slash'"></i>
              </button>
            </div>
          </div>

          <div class="form-group">
            <label for="confirmPassword" class="form-label">تکرار رمز عبور</label>
            <div class="input-group">
              <i class="bi bi-lock-fill input-icon"></i>
              <input v-model="confirmPassword"
                     :type="confirmPasswordType"
                     class="form-control"
                     id="confirmPassword"
                     placeholder="رمز عبور خود را تکرار کنید"
                     required />
              <button type="button"
                      class="password-toggle"
                      @click="togglePassword('confirm')">
                <i class="bi" :class="confirmPasswordType === 'password' ? 'bi-eye' : 'bi-eye-slash'"></i>
              </button>
            </div>
          </div>

          <div class="form-options">
            <div class="checkbox-container">
              <input type="checkbox" id="agreeTerms" v-model="agreeTerms" />
              <label for="agreeTerms">با <a href="#" class="forgot-link">قوانین و شرایط</a> موافقم</label>
            </div>
          </div>

          <button type="submit" class="btn-primary" :disabled="isLoading">
            <span v-if="isLoading">
              <i class="bi bi-arrow-repeat spin"></i> در حال ثبت‌نام...
            </span>
            <span v-else>
              <i class="bi bi-person-plus me-2"></i> ایجاد حساب
            </span>
          </button>

          <div class="divider">
            <span class="divider-text">یا با</span>
          </div>

          <div class="social-login">
            <button type="button" class="social-btn google-btn">
              <i class="bi bi-google"></i> گوگل
            </button>
            <button type="button" class="social-btn linkedin-btn">
              <i class="bi bi-linkedin"></i> لینکدین
            </button>
          </div>
        </form>
      </div>
    </div>
  </main>
</template>
<script>
  import { ref } from "vue";
  import api from "../api/axios";
  import { useToast } from "vue-toastification";

  export default {
    setup() {
      const toast = useToast();
      const showLogin = ref(true);

      // فیلدها
      const companyName = ref("");
      const email = ref("");
      const password = ref("");
      const confirmPassword = ref("");
      const agreeTerms = ref(false);
      const isLoading = ref(false);

      // وضعیت نمایش پسورد
      const loginPasswordType = ref("password");
      const registerPasswordType = ref("password");
      const confirmPasswordType = ref("password");

      const togglePassword = (type) => {
        if (type === "login")
          loginPasswordType.value =
            loginPasswordType.value === "password" ? "text" : "password";
        else if (type === "register")
          registerPasswordType.value =
            registerPasswordType.value === "password" ? "text" : "password";
        else
          confirmPasswordType.value =
            confirmPasswordType.value === "password" ? "text" : "password";
      };

      const submitRegister = async () => {
        // اعتبارسنجی سمت کلاینت
        if (!companyName.value || !email.value || !password.value || !confirmPassword.value) {
          toast.error("لطفاً همه فیلدها را پر کنید");
          return;
        }
        if (password.value !== confirmPassword.value) {
          toast.error("رمز عبور و تکرار آن یکسان نیستند");
          return;
        }
        if (!agreeTerms.value) {
          toast.error("باید با قوانین و شرایط موافقت کنید");
          return;
        }

        isLoading.value = true;
        try {
          const response = await api.post("/auth/register", {
            companyName: companyName.value,
            email: email.value,
            password: password.value
          });

          if (response.status === 201) {
            toast.success("ثبت‌نام با موفقیت انجام شد ✅");
            // ریست فرم
            companyName.value = "";
            email.value = "";
            password.value = "";
            confirmPassword.value = "";
            agreeTerms.value = false;
            showLogin.value = true;
          }
        } catch (error) {
          const data = error.response?.data;

          // نمایش خطاهای فیلدها
          if (data?.errors) {
            Object.entries(data.errors).forEach(([field, messages]) => {
              messages.forEach(msg => toast.error(msg));
            });
          }
          // اگر فقط پیام عمومی باشد
          else {
            const msg = data?.message || "خطا در ارتباط با سرور";
            toast.error(msg);
          }
        } finally {
          isLoading.value = false;
        }
      };

      return {
        showLogin,
        companyName,
        email,
        password,
        confirmPassword,
        agreeTerms,
        loginPasswordType,
        registerPasswordType,
        confirmPasswordType,
        togglePassword,
        submitRegister,
        isLoading
      };
    }
  };
</script>


<style scoped>
  .spin {
    animation: spin 1s linear infinite;
  }

  @keyframes spin {
    0% {
      transform: rotate(0deg);
    }

    100% {
      transform: rotate(360deg);
    }
  }
</style>
