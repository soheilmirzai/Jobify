<template>
  <section class="edit-section">
    <div class="container">
      <div class="edit-card">
        <div class="edit-header">
          <h1 class="edit-title">ویرایش اطلاعات شرکت</h1>
          <p class="edit-subtitle">اطلاعات شرکت خود را به‌روزرسانی کنید</p>
        </div>

        <div class="edit-body">
          <form @submit.prevent="submitEdit" enctype="multipart/form-data">
            <!-- آپلود لوگو -->
            <div class="logo-upload-container">
              <img :src="logoPreview || defaultLogo" alt="Company Logo" class="logo-preview" />
              <label for="logoUpload" class="logo-upload-btn">
                <i class="bi bi-cloud-arrow-up me-2"></i>
                آپلود لوگو
              </label>
              <input type="file"
                     id="logoUpload"
                     accept="image/*"
                     @change="handleLogoUpload"
                     class="d-none" />
            </div>

            <!-- فیلدهای پروفایل -->
            <div class="row">
              <div class="col-md-6">
                <label>نام کامل</label>
                <input v-model="form.fullName" type="text" class="form-control" />
              </div>
              <div class="col-md-6">
                <label>نام شرکت</label>
                <input v-model="form.companyName" type="text" class="form-control" />
              </div>
            </div>

            <div class="row">
              <div class="col-md-6">
                <label>ایمیل</label>
                <input v-model="form.email" type="email" class="form-control" />
              </div>
              <div class="col-md-6">
                <label>سال تأسیس</label>
                <input v-model="form.establishedYear" type="number" class="form-control" />
              </div>
            </div>

            <div class="row">
              <div class="col-md-6">
                <label>مدیرعامل</label>
                <input v-model="form.ceoName" type="text" class="form-control" />
              </div>
              <div class="col-md-6">
                <label>تعداد کارکنان</label>
                <input v-model="form.employeeCount" type="text" class="form-control" />
              </div>
            </div>

            <div class="row">
              <div class="col-md-6">
                <label>وب‌سایت</label>
                <input v-model="form.website" type="url" class="form-control" />
              </div>
              <div class="col-md-6">
                <label>موقعیت</label>
                <input v-model="form.location" type="text" class="form-control" />
              </div>
            </div>

            <div class="row">
              <div class="col-md-6">
                <label>حوزه فعالیت</label>
                <input v-model="form.businessArea" type="text" class="form-control" />
              </div>
              <div class="col-md-6">
                <label>فناوری‌ها</label>
                <input v-model="form.usedTechnologies" type="text" class="form-control" />
              </div>
            </div>

            <label>توضیحات</label>
            <textarea v-model="form.description" rows="4" class="form-control"></textarea>

            <!-- رمز عبور جدید با toggle -->
            <label>رمز عبور جدید</label>
            <div class="input-group mb-3">
              <input :type="showPassword ? 'text' : 'password'" v-model="form.newPassword" class="form-control"
                     placeholder="در صورت عدم تغییر، خالی بگذارید" />
              <button type="button" class="btn btn-outline-secondary" @click="togglePassword">
                <i class="bi" :class="showPassword ? 'bi-eye-slash' : 'bi-eye'"></i>
              </button>
            </div>

            <!-- دکمه‌ها -->
            <div class="d-flex gap-3 mt-4">
              <button type="submit" class="btn btn-save">
                <i class="bi bi-check-circle me-2"></i> ذخیره تغییرات
              </button>
              <button type="button" @click="router.push('/companypage')" class="btn btn-cancel">
                <i class="bi bi-x-circle me-2"></i> انصراف
              </button>
            </div>
          </form>
        </div>
      </div>
    </div>
  </section>
</template>

<script>
  import { ref, onMounted } from "vue";
  import { useToast } from "vue-toastification";
  import { useRouter } from "vue-router";
  import api from "../api/axios";

  export default {
    setup() {
      const toast = useToast();
      const router = useRouter();

      const defaultLogo = "https://cdn.pixabay.com/photo/2017/01/08/21/11/logo-1964128_1280.png";
      const logoPreview = ref(null);
      const logoFile = ref(null);
      const showPassword = ref(false);

      const form = ref({
        fullName: "",
        companyName: "",
        email: "",
        newPassword: "",
        establishedYear: "",
        ceoName: "",
        employeeCount: "",
        website: "",
        location: "",
        businessArea: "",
        usedTechnologies: "",
        description: "",
      });

      // دریافت اطلاعات فعلی شرکت
      const fetchProfile = async () => {
        try {
          const res = await api.get("/company/profile", { withCredentials: true });

          let logoUrl = res.data.logoUrl
            ? res.data.logoUrl.startsWith("/") ? res.data.logoUrl : `/${res.data.logoUrl}`
            : null;

          if (logoUrl) logoUrl += `?t=${Date.now()}`;

          // اطمینان از پر شدن نام کامل از دیتابیس
          form.value = { ...res.data, newPassword: "", fullName: res.data.fullName || "" };
          logoPreview.value = logoUrl;
        } catch (e) {
          toast.error("خطا در دریافت اطلاعات");
        }
      };

      // آپلود و پیش‌نمایش لوگو
      const handleLogoUpload = (e) => {
        const file = e.target.files[0];
        if (!file) return;
        logoFile.value = file;

        const reader = new FileReader();
        reader.onload = () => {
          logoPreview.value = reader.result;
        };
        reader.readAsDataURL(file);
      };

      // نمایش/پنهان کردن رمز عبور
      const togglePassword = () => {
        showPassword.value = !showPassword.value;
      };

      // ارسال فرم به سرور
      const submitEdit = async () => {
        // بررسی خالی بودن نام کامل
        if (!form.value.fullName || form.value.fullName.trim() === "") {
          toast.error("نام کامل نمی‌تواند خالی باشد");
          return;
        }

        try {
          const formData = new FormData();
          Object.keys(form.value).forEach((key) => {
            if (form.value[key] !== null && form.value[key] !== undefined) {
              formData.append(key, form.value[key]);
            }
          });

          if (logoFile.value) formData.append("logoFile", logoFile.value);

          const res = await api.put("/company/edit", formData, {
            withCredentials: true,
            headers: { "Content-Type": "multipart/form-data" },
          });

          if (res.status === 200) {
            toast.success("پروفایل با موفقیت بروزرسانی شد ✅");
            router.push("/companypage");
          }
        } catch (e) {
          toast.error("خطا در ذخیره تغییرات");
        }
      };

      onMounted(fetchProfile);

      return {
        form,
        logoPreview,
        defaultLogo,
        logoFile,
        handleLogoUpload,
        submitEdit,
        router,
        showPassword,
        togglePassword,
      };
    },
  };
</script>

<style scoped>
  .logo-upload-container {
    display: flex;
    align-items: center;
    gap: 10px;
    margin-bottom: 15px;
  }

  .logo-preview {
    width: 80px;
    height: 80px;
    object-fit: contain;
    border-radius: 5px;
    border: 1px solid #ddd;
  }

  .logo-upload-btn {
    cursor: pointer;
    display: flex;
    align-items: center;
  }

  .btn-save {
    background-color: #0d6efd;
    color: white;
  }

  .btn-cancel {
    background-color: #dc3545;
    color: white;
  }
</style>
