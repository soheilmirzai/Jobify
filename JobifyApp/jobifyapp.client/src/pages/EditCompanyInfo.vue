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

            <!-- فیلدها -->
            <div class="row">
              <div class="col-md-6">
                <label>نام شرکت</label>
                <input v-model="form.companyName" type="text" class="form-control" />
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
                <label>ایمیل</label>
                <input v-model="form.email" type="email" class="form-control" />
              </div>
              <div class="col-md-6">
                <label>وب‌سایت</label>
                <input v-model="form.website" type="url" class="form-control" />
              </div>
            </div>

            <div class="row">
              <div class="col-md-6">
                <label>موقعیت</label>
                <input v-model="form.location" type="text" class="form-control" />
              </div>
              <div class="col-md-6">
                <label>حوزه فعالیت</label>
                <input v-model="form.businessArea" type="text" class="form-control" />
              </div>
            </div>

            <label>فناوری‌ها</label>
            <input v-model="form.usedTechnologies" type="text" class="form-control" />

            <label>توضیحات</label>
            <textarea v-model="form.description" rows="4" class="form-control"></textarea>

            <label>رمز عبور جدید</label>
            <input v-model="form.newPassword"
                   type="password"
                   class="form-control"
                   placeholder="در صورت عدم تغییر، خالی بگذارید" />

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

      const defaultLogo =
        "https://cdn.pixabay.com/photo/2017/01/08/21/11/logo-1964128_1280.png";
      const logoPreview = ref(null);
      const logoFile = ref(null);

      const form = ref({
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
            ? res.data.logoUrl.startsWith("/")
              ? res.data.logoUrl
              : `/${res.data.logoUrl}`
            : null;

          // اضافه کردن timestamp برای جلوگیری از کش مرورگر
          if (logoUrl) {
            logoUrl += `?t=${Date.now()}`;
          }

          form.value = { ...res.data, newPassword: "" };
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
          // پیش‌نمایش را مستقیم بگذار
          logoPreview.value = reader.result;
        };
        reader.readAsDataURL(file);
      };


      // ارسال فرم به سرور
      const submitEdit = async () => {
        try {
          const formData = new FormData();
          Object.keys(form.value).forEach((key) => {
            if (form.value[key] !== null && form.value[key] !== undefined) {
              formData.append(key, form.value[key]);
            }
          });

          if (logoFile.value) {
            formData.append("logoFile", logoFile.value);
          }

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
      };
    },
  };
</script>
