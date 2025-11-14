<template>
  <section class="edit-section">
    <div class="container">
      <div class="edit-card">
        <div class="edit-header">
          <h1 class="edit-title">ویرایش آگهی شغلی</h1>
          <p class="edit-subtitle">آگهی شغلی خود را ویرایش کنید</p>
        </div>

        <div class="edit-body">
          <div v-if="loading" class="text-center py-4">
            <div class="spinner-border text-primary" role="status">
              <span class="visually-hidden">در حال بارگذاری...</span>
            </div>
            <p class="mt-2">در حال بارگذاری آگهی...</p>
          </div>

          <div v-else-if="error" class="alert alert-danger text-center">
            {{ error }}
          </div>

          <form v-else @submit.prevent="submitJobPost">
            <!-- Job Title -->
            <div class="form-group">
              <label for="jobTitle" class="form-label">عنوان آگهی *</label>
              <div class="input-with-icon">
                <i class="bi bi-briefcase input-icon"></i>
                <input v-model="formData.title"
                       type="text"
                       class="form-control"
                       id="jobTitle"
                       placeholder="مثلاً: توسعه‌دهنده Front-end"
                       :class="{ 'is-invalid': errors.title }">
              </div>
              <div v-if="errors.title" class="invalid-feedback d-block">{{ errors.title }}</div>
            </div>

            <!-- Job Description -->
            <div class="form-group">
              <label for="jobDescription" class="form-label">شرح شغلی *</label>
              <textarea v-model="formData.jobDescription"
                        class="form-control"
                        id="jobDescription"
                        rows="6"
                        placeholder="شرح کامل مسئولیت‌ها و وظایف شغلی را وارد کنید"
                        :class="{ 'is-invalid': errors.jobDescription }"></textarea>
              <div v-if="errors.jobDescription" class="invalid-feedback d-block">{{ errors.jobDescription }}</div>
            </div>

            <!-- Required Skills -->
            <div class="form-group">
              <label class="form-label">مهارت‌های لازم</label>
              <div class="skills-container">
                <div v-for="(skill, index) in formData.skills" :key="index" class="skill-tag">
                  {{ skill }}
                  <button type="button" class="skill-remove" @click="removeSkill(index)">
                    <i class="bi bi-x"></i>
                  </button>
                </div>
              </div>
              <div class="add-skill-container">
                <input v-model="newSkill"
                       type="text"
                       class="form-control"
                       placeholder="مهارت جدید را وارد کنید"
                       @keypress.enter.prevent="addSkill">
                <button type="button" class="btn btn-save" @click="addSkill">
                  <i class="bi bi-plus-circle me-1"></i>
                  افزودن
                </button>
              </div>
            </div>

            <div class="row">
              <!-- Military Service Status -->
              <div class="col-md-6">
                <div class="form-group">
                  <label class="form-label">وضعیت سربازی</label>
                  <div class="radio-group">
                    <div class="radio-option">
                      <input v-model="formData.militaryStatus"
                             type="radio"
                             id="militaryConscription"
                             :value="MilitaryStatus.Conscription">
                      <label for="militaryConscription">مشمول</label>
                    </div>
                    <div class="radio-option">
                      <input v-model="formData.militaryStatus"
                             type="radio"
                             id="militaryExempt"
                             :value="MilitaryStatus.Exempted">
                      <label for="militaryExempt">معاف</label>
                    </div>
                    <div class="radio-option">
                      <input v-model="formData.militaryStatus"
                             type="radio"
                             id="militaryCompleted"
                             :value="MilitaryStatus.Completed">
                      <label for="militaryCompleted">انجام شده</label>
                    </div>
                  </div>
                </div>
              </div>

              <!-- Work Experience -->
              <div class="col-md-6">
                <div class="form-group">
                  <label for="workExperience" class="form-label">حداقل سابقه کاری (سال)</label>
                  <div class="input-with-icon">
                    <i class="bi bi-clock-history input-icon"></i>
                    <input v-model.number="formData.minExperience"
                           type="number"
                           class="form-control"
                           id="workExperience"
                           min="0"
                           max="50">
                  </div>
                </div>
              </div>
            </div>

            <div class="row">
              <!-- Minimum Education -->
              <div class="col-md-6">
                <div class="form-group">
                  <label for="educationLevel" class="form-label">حداقل مدرک تحصیلی</label>
                  <div class="input-with-icon">
                    <i class="bi bi-mortarboard input-icon"></i>
                    <input v-model="formData.minEducation"
                           type="text"
                           class="form-control"
                           id="educationLevel"
                           placeholder="مثلاً: کارشناسی">
                  </div>
                </div>
              </div>

              <!-- Cooperation Type -->
              <div class="col-md-6">
                <div class="form-group">
                  <label class="form-label">نوع همکاری</label>
                  <div class="radio-group">
                    <div class="radio-option">
                      <input v-model="formData.employmentType"
                             type="radio"
                             id="coopFullTime"
                             :value="EmploymentType.FullTime">
                      <label for="coopFullTime">تمام وقت</label>
                    </div>
                    <div class="radio-option">
                      <input v-model="formData.employmentType"
                             type="radio"
                             id="coopPartTime"
                             :value="EmploymentType.PartTime">
                      <label for="coopPartTime">پاره وقت</label>
                    </div>
                    <div class="radio-option">
                      <input v-model="formData.employmentType"
                             type="radio"
                             id="coopRemote"
                             :value="EmploymentType.Remote">
                      <label for="coopRemote">دورکاری</label>
                    </div>
                  </div>
                </div>
              </div>
            </div>

            <div class="row">
              <!-- Salary -->
              <div class="col-md-6">
                <div class="form-group">
                  <label for="salary" class="form-label">محدوده حقوق (تومان)</label>
                  <div class="input-with-icon">
                    <i class="bi bi-currency-exchange input-icon"></i>
                    <input v-model="formData.salaryRange"
                           type="text"
                           class="form-control"
                           id="salary"
                           placeholder="مثلاً: ۸,۰۰۰,۰۰۰ - ۱۰,۰۰۰,۰۰۰">
                  </div>
                </div>
              </div>

              <!-- Gender -->
              <div class="col-md-6">
                <div class="form-group">
                  <label class="form-label">جنسیت</label>
                  <div class="radio-group">
                    <div class="radio-option">
                      <input v-model="formData.genderRequirement"
                             type="radio"
                             id="genderMale"
                             :value="GenderRequirement.Male">
                      <label for="genderMale">مرد</label>
                    </div>
                    <div class="radio-option">
                      <input v-model="formData.genderRequirement"
                             type="radio"
                             id="genderFemale"
                             :value="GenderRequirement.Female">
                      <label for="genderFemale">زن</label>
                    </div>
                    <div class="radio-option">
                      <input v-model="formData.genderRequirement"
                             type="radio"
                             id="genderBoth"
                             :value="GenderRequirement.Both">
                      <label for="genderBoth">هر دو</label>
                    </div>
                  </div>
                </div>
              </div>
            </div>

            <div class="row">
              <!-- Job Category -->
              <div class="col-md-6">
                <div class="form-group">
                  <label for="jobCategory" class="form-label">دسته‌بندی شغلی *</label>
                  <div class="input-with-icon">
                    <i class="bi bi-tags input-icon"></i>
                    <select v-model.number="formData.categoryId"
                            class="form-select"
                            id="jobCategory"
                            :class="{ 'is-invalid': errors.categoryId }">
                      <option value="0">لطفاً انتخاب کنید</option>
                      <option v-for="category in jobCategories" :key="category.id" :value="category.id">
                        {{ category.name }}
                      </option>
                    </select>
                  </div>
                  <div v-if="errors.categoryId" class="invalid-feedback d-block">{{ errors.categoryId }}</div>
                </div>
              </div>

              <!-- City -->
              <div class="col-md-6">
                <div class="form-group">
                  <label for="city" class="form-label">شهر یا محل استخدام *</label>
                  <div class="input-with-icon">
                    <i class="bi bi-geo-alt input-icon"></i>
                    <select v-model.number="formData.cityId"
                            class="form-select"
                            id="city"
                            :class="{ 'is-invalid': errors.cityId }">
                      <option value="0">لطفاً انتخاب کنید</option>
                      <option v-for="city in cities" :key="city.id" :value="city.id">
                        {{ city.name }}
                      </option>
                    </select>
                  </div>
                  <div v-if="errors.cityId" class="invalid-feedback d-block">{{ errors.cityId }}</div>
                </div>
              </div>
            </div>

            <!-- Form Actions -->
            <div class="d-flex gap-3 mt-4">
              <button type="submit" class="btn btn-save" :disabled="isLoading">
                <span v-if="isLoading">
                  <i class="bi bi-arrow-repeat spin me-2"></i>
                  در حال ارسال...
                </span>
                <span v-else>
                  <i class="bi bi-check-circle me-2"></i>
                  به‌روزرسانی آگهی
                </span>
              </button>
              <button type="button" class="btn btn-cancel" @click="goToCompanyPage" :disabled="isLoading">
                <i class="bi bi-x-circle me-2"></i>
                انصراف
              </button>
            </div>
          </form>
        </div>
      </div>
    </div>
  </section>
</template>

<script>
  import { ref, reactive, onMounted } from 'vue'
  import { useRouter, useRoute } from 'vue-router'
  import api from '../api/axios'
  import { useToast } from 'vue-toastification'

  // Enums matching the backend
  const EmploymentType = {
    FullTime: 0,
    PartTime: 1,
    Remote: 2
  }

  const GenderRequirement = {
    Male: 0,
    Female: 1,
    Both: 2
  }

  const MilitaryStatus = {
    Conscription: 0,
    Exempted: 1,
    Completed: 2
  }

  export default {
    name: 'EditJobPost',
    setup() {
      const toast = useToast()
      const router = useRouter()
      const route = useRoute()

      const isLoading = ref(false)
      const loading = ref(true)
      const error = ref('')
      const jobCategories = ref([])
      const cities = ref([])
      const newSkill = ref('')

      const formData = reactive({
        id: 0,
        title: '',
        jobDescription: '',
        categoryId: 0,
        cityId: 0,
        salaryRange: '',
        employmentType: EmploymentType.FullTime,
        genderRequirement: GenderRequirement.Both,
        militaryStatus: MilitaryStatus.Completed,
        minExperience: 0,
        minEducation: '',
        skills: []
      })

      const errors = reactive({
        title: '',
        jobDescription: '',
        categoryId: '',
        cityId: ''
      })

      // Load job post data
      const loadJobPostData = async () => {
        try {
          const jobPostId = route.params.id

          // Load job categories, cities, and job post data in parallel
          const [categoriesResponse, citiesResponse, jobPostResponse] = await Promise.all([
            api.get('/company/job-categories'),
            api.get('/company/cities'),
            api.get(`/company/jobpost/${jobPostId}`)
          ])

          jobCategories.value = categoriesResponse.data
          cities.value = citiesResponse.data

          const jobPost = jobPostResponse.data

          // Fill form with existing data
          formData.id = jobPost.id
          formData.title = jobPost.title
          formData.jobDescription = jobPost.jobDescription
          formData.categoryId = jobPost.categoryId
          formData.cityId = jobPost.cityId
          formData.salaryRange = jobPost.salaryRange || ''
          formData.employmentType = jobPost.employmentType
          formData.genderRequirement = jobPost.genderRequirement
          formData.militaryStatus = jobPost.militaryStatus
          formData.minExperience = jobPost.minExperience || 0
          formData.minEducation = jobPost.minEducation || ''
          formData.skills = jobPost.jobPostSkills ? jobPost.jobPostSkills.map(skill => skill.skillName) : []

          loading.value = false
        } catch (err) {
          console.error('Error loading job post data:', err)
          if (err.response?.status === 404) {
            error.value = 'آگهی مورد نظر یافت نشد'
          } else if (err.response?.status === 403) {
            error.value = 'شما مجوز دسترسی به این آگهی را ندارید'
          } else {
            error.value = 'خطا در بارگذاری اطلاعات آگهی'
          }
          loading.value = false
        }
      }

      // Add skill
      const addSkill = () => {
        const skill = newSkill.value.trim()
        if (skill && !formData.skills.includes(skill)) {
          formData.skills.push(skill)
          newSkill.value = ''
        }
      }

      // Remove skill
      const removeSkill = (index) => {
        formData.skills.splice(index, 1)
      }

      // Validate form
      const validateForm = () => {
        let isValid = true

        // Reset errors
        Object.keys(errors).forEach(key => errors[key] = '')

        if (!formData.title.trim()) {
          errors.title = 'عنوان آگهی نمی‌تواند خالی باشد'
          isValid = false
        }

        if (!formData.jobDescription.trim()) {
          errors.jobDescription = 'شرح شغلی نمی‌تواند خالی باشد'
          isValid = false
        }

        if (!formData.categoryId || formData.categoryId <= 0) {
          errors.categoryId = 'دسته‌بندی شغلی معتبر انتخاب نشده است'
          isValid = false
        }

        if (!formData.cityId || formData.cityId <= 0) {
          errors.cityId = 'شهر یا محل استخدام معتبر انتخاب نشده است'
          isValid = false
        }

        return isValid
      }

      // Go to company page
      const goToCompanyPage = () => {
        router.push('/companypage')
      }

      // Submit form
      const submitJobPost = async () => {
        if (!validateForm()) {
          toast.error('لطفاً فیلدهای اجباری را پر کنید')
          return
        }

        isLoading.value = true

        try {
          // استفاده از PUT برای ویرایش آگهی
          const response = await api.put('/company/edit-jobpost', formData)

          if (response.status === 200) {
            toast.success('آگهی با موفقیت ویرایش شد ✅')

            // هدایت به صفحه companypage بعد از 1.5 ثانیه
            setTimeout(() => {
              router.push('/companypage')
            }, 1500)
          }
        } catch (err) {
          console.error('Error updating job post:', err)
          const errorData = err.response?.data
          if (errorData?.message) {
            toast.error(errorData.message)
          } else if (err.response?.status === 403) {
            toast.error('شما مجوز ویرایش این آگهی را ندارید')
          } else if (err.response?.status === 404) {
            toast.error('آگهی مورد نظر یافت نشد')
          } else {
            toast.error('خطا در ویرایش آگهی')
          }
        } finally {
          isLoading.value = false
        }
      }

      onMounted(() => {
        loadJobPostData()
      })

      return {
        formData,
        errors,
        isLoading,
        loading,
        error,
        jobCategories,
        cities,
        newSkill,
        EmploymentType,
        GenderRequirement,
        MilitaryStatus,
        addSkill,
        removeSkill,
        submitJobPost,
        goToCompanyPage
      }
    }
  }
</script>

<style scoped>
  .skills-container {
    display: flex;
    flex-wrap: wrap;
    gap: 8px;
    margin-bottom: 10px;
    min-height: 40px;
    padding: 8px;
    border: 1px solid #e0e0e0;
    border-radius: 8px;
  }

  .skill-tag {
    background: #e3f2fd;
    color: #1976d2;
    padding: 4px 12px;
    border-radius: 16px;
    font-size: 14px;
    display: flex;
    align-items: center;
    gap: 6px;
  }

  .skill-remove {
    background: none;
    border: none;
    color: #f44336;
    cursor: pointer;
    padding: 0;
    font-size: 14px;
  }

  .add-skill-container {
    display: flex;
    gap: 10px;
  }

    .add-skill-container .form-control {
      flex: 1;
    }

  .is-invalid {
    border-color: #dc3545 !important;
  }

  .invalid-feedback {
    color: #dc3545;
    font-size: 14px;
    margin-top: 4px;
  }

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

  .btn:disabled {
    opacity: 0.6;
    cursor: not-allowed;
  }

  .alert {
    margin-bottom: 0;
  }
</style>
