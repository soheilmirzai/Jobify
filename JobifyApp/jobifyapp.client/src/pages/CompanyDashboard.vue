<template>
  <section class="company-info-section">
    <div class="container">
      <div class="company-card">
        <div class="company-header">
          <div class="company-main-info">
            <img src="https://cdn.pixabay.com/photo/2017/01/08/21/11/logo-1964128_1280.png" alt="Company Logo" class="company-logo">
            <div class="company-text-info">
              <h1 class="company-name">شرکت فناوری اطلاعات نوآوران</h1>
              <p class="company-tagline">ارائه دهنده راهکارهای نوآورانه در حوزه فناوری اطلاعات و نرم‌افزار</p>
            </div>
          </div>
        </div>

        <div class="company-details">
          <div class="details-grid">
            <div class="info-item">
              <div class="info-icon">
                <i class="bi bi-calendar-event"></i>
              </div>
              <div class="info-content">
                <h5>سال تأسیس</h5>
                <p>۱۳۹۵</p>
              </div>
            </div>

            <div class="info-item">
              <div class="info-icon">
                <i class="bi bi-geo-alt"></i>
              </div>
              <div class="info-content">
                <h5>موقعیت</h5>
                <p>تهران، خیابان ولیعصر، پلاک ۱۲۳۴</p>
              </div>
            </div>

            <div class="info-item">
              <div class="info-icon">
                <i class="bi bi-briefcase"></i>
              </div>
              <div class="info-content">
                <h5>حوزه فعالیت</h5>
                <p>توسعه نرم‌افزار، فناوری اطلاعات، هوش مصنوعی</p>
              </div>
            </div>

            <div class="info-item">
              <div class="info-icon">
                <i class="bi bi-people"></i>
              </div>
              <div class="info-content">
                <h5>تعداد کارکنان</h5>
                <p>۱۵۰-۲۰۰ نفر</p>
              </div>
            </div>

            <div class="info-item">
              <div class="info-icon">
                <i class="bi bi-envelope"></i>
              </div>
              <div class="info-content">
                <h5>ایمیل</h5>
                <p>info@novin-tech.ir</p>
              </div>
            </div>

            <div class="info-item">
              <div class="info-icon">
                <i class="bi bi-globe"></i>
              </div>
              <div class="info-content">
                <h5>وبسایت</h5>
                <p>www.novin-tech.ir</p>
              </div>
            </div>
          </div>

          <button class="btn-edit-company">
            <i class="bi bi-pencil-square me-2"></i>
            ویرایش اطلاعات شرکت
          </button>
        </div>
      </div>
    </div>
  </section>

  <!-- Job Listings -->
  <section class="job-listings">
    <div class="container">
      <div class="section-header">
        <h2 class="section-title">آگهی‌های شغلی شرکت</h2>
        <button class="btn-add-job">
          <i class="bi bi-plus-circle me-2"></i>
          افزودن آگهی جدید
        </button>
      </div>

      <div class="row">
        <!-- Job Card 1 -->
        <div class="col-lg-6">
          <div class="job-card">
            <div class="job-header">
              <div class="job-category-side">
                <span class="job-category">توسعه نرم‌افزار</span>
                <span class="job-date">5 روز پیش</span>
              </div>
              <img src="https://cdn.pixabay.com/photo/2017/01/08/21/11/logo-1964128_1280.png" alt="Company Logo" class="company-logo-small">
              <div class="job-info">
                <h3 class="job-title">توسعه دهنده فرانت‌اند</h3>
                <p class="company-name-small">شرکت فناوری اطلاعات نوآوران</p>
              </div>
            </div>
            <div class="job-details">
              <div class="job-meta">
                <div class="meta-item">
                  <i class="bi bi-geo-alt"></i>
                  <span>تهران</span>
                </div>
                <div class="meta-item">
                  <i class="bi bi-cash"></i>
                  <span>۱۲-۱۸ میلیون تومان</span>
                </div>
                <div class="meta-item">
                  <i class="bi bi-clock"></i>
                  <span>تمام وقت</span>
                </div>
              </div>
              <div class="job-actions">
                <button class="btn-edit">
                  <i class="bi bi-pencil-square me-1"></i> ویرایش
                </button>
                <button class="btn-delete">
                  <i class="bi bi-trash me-1"></i> حذف
                </button>
              </div>
            </div>
          </div>
        </div>

        <!-- Job Card 2 -->
        <div class="col-lg-6">
          <div class="job-card">
            <div class="job-header">
              <div class="job-category-side">
                <span class="job-category">طراحی و گرافیک</span>
                <span class="job-date">3 روز پیش</span>
              </div>
              <img src="https://cdn.pixabay.com/photo/2017/01/08/21/11/logo-1964128_1280.png" alt="Company Logo" class="company-logo-small">
              <div class="job-info">
                <h3 class="job-title">طراح UI/UX</h3>
                <p class="company-name-small">شرکت فناوری اطلاعات نوآوران</p>
              </div>
            </div>
            <div class="job-details">
              <div class="job-meta">
                <div class="meta-item">
                  <i class="bi bi-geo-alt"></i>
                  <span>اصفهان</span>
                </div>
                <div class="meta-item">
                  <i class="bi bi-cash"></i>
                  <span>۱۰-۱۵ میلیون تومان</span>
                </div>
                <div class="meta-item">
                  <i class="bi bi-clock"></i>
                  <span>دورکاری</span>
                </div>
              </div>
              <div class="job-actions">
                <button class="btn-edit">
                  <i class="bi bi-pencil-square me-1"></i> ویرایش
                </button>
                <button class="btn-delete">
                  <i class="bi bi-trash me-1"></i> حذف
                </button>
              </div>
            </div>
          </div>
        </div>

        <!-- Job Card 3 -->
        <div class="col-lg-6">
          <div class="job-card">
            <div class="job-header">
              <div class="job-category-side">
                <span class="job-category">بازاریابی و فروش</span>
                <span class="job-date">1 روز پیش</span>
              </div>
              <img src="https://cdn.pixabay.com/photo/2017/01/08/21/11/logo-1964128_1280.png" alt="Company Logo" class="company-logo-small">
              <div class="job-info">
                <h3 class="job-title">متخصص بازاریابی دیجیتال</h3>
                <p class="company-name-small">شرکت فناوری اطلاعات نوآوران</p>
              </div>
            </div>
            <div class="job-details">
              <div class="job-meta">
                <div class="meta-item">
                  <i class="bi bi-geo-alt"></i>
                  <span>مشهد</span>
                </div>
                <div class="meta-item">
                  <i class="bi bi-cash"></i>
                  <span>۸-۱۲ میلیون تومان</span>
                </div>
                <div class="meta-item">
                  <i class="bi bi-clock"></i>
                  <span>پاره وقت</span>
                </div>
              </div>
              <div class="job-actions">
                <button class="btn-edit">
                  <i class="bi bi-pencil-square me-1"></i> ویرایش
                </button>
                <button class="btn-delete">
                  <i class="bi bi-trash me-1"></i> حذف
                </button>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </section>
</template>
