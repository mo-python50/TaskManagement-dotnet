<h1 align="center">Task Management App</h1>

<p align="center">
  <strong>تطبيق متكامل لإدارة المهام باستخدام ASP.NET Core و Entity Framework Core و JavaScript</strong><br />
  A full-stack task management app with ASP.NET Core, EF Core and JavaScript
</p>

<p align="center">
  <img alt=".NET" src="https://img.shields.io/badge/.NET-10%20LTS-512bd4?style=flat-square&logo=dotnet&logoColor=white" />
  <img alt="C#" src="https://img.shields.io/badge/C%23-Minimal%20API-285f87?style=flat-square" />
  <img alt="EF Core" src="https://img.shields.io/badge/EF%20Core-10-0f795e?style=flat-square" />
  <img alt="SQL Server" src="https://img.shields.io/badge/SQL%20Server-LocalDB-ba2121?style=flat-square&logo=microsoftsqlserver&logoColor=white" />
  <img alt="JavaScript" src="https://img.shields.io/badge/JavaScript-Vanilla-ba7517?style=flat-square&logo=javascript&logoColor=white" />
  <img alt="Bootcamp" src="https://img.shields.io/badge/Elm-.NET%20Bootcamp-10211c?style=flat-square" />
</p>

<p align="center"><a href="#العربية">العربية</a> · <a href="#english">English</a></p>

---

<a id="العربية"></a>

## المشروع في سطر واحد

تطبيق ويب لإدارة المهام: تضيف مهمة، وتعدّلها، وتعلّمها كمكتملة، وتحذفها. البيانات تُحفظ في **SQL Server**، والواجهة تتصل بها عبر **API** مبني بـ **ASP.NET Core**.

## طبقات التطبيق

| الطبقة | التقنية | وظيفتها |
|---|---|---|
| **الواجهة** | HTML و CSS و JavaScript | تعرض المهام وترسل طلبات المستخدم |
| **الواجهة البرمجية (API)** | ASP.NET Core Minimal API | تستقبل الطلبات وترد بالبيانات بصيغة JSON |
| **الوصول للبيانات** | Entity Framework Core | يترجم كود C# إلى استعلامات SQL |
| **قاعدة البيانات** | SQL Server LocalDB | تحفظ المهام |

## المميزات

- إضافة المهام وعرضها وتعديلها وحذفها.
- أولوية لكل مهمة: منخفضة أو متوسطة أو عالية.
- تاريخ استحقاق، مع تمييز المهام المتأخرة.
- **تصنيف المهام:**
  - **عمل:** يُكتب معها اسم المشروع.
  - **دراسة:** يُكتب معها اسم المادة.
  - **غير ذلك:** بدون معلومات إضافية.
- وصف وملاحظات لكل مهمة.
- فلترة: الكل، أو غير المكتملة، أو المكتملة، أو حسب التصنيف.
- التحقق من المدخلات في الواجهة وفي الـ API.

## طريقة التشغيل

تحتاج **Visual Studio 2026** مع حزمة **ASP.NET and web development**، و **.NET 10 SDK**.

```bash
git clone https://github.com/mo-python50/TaskManagement-dotnet.git
```

1. افتح المشروع في Visual Studio.
2. من القائمة: Tools ← NuGet Package Manager ← Package Manager Console، ثم نفّذ:
   ```
   Update-Database
   ```
   هذا الأمر ينشئ قاعدة البيانات `TaskManagementDb` تلقائيًا.
3. اضغط **F5**، وستفتح الواجهة في المتصفح.

## الواجهة البرمجية (API)

| الطلب | المسار | الوظيفة | الرد |
|---|---|---|---|
| GET | `/api/tasks` | كل المهام (فلترة: `?priority=` و `?category=` و `?done=`) | 200 |
| GET | `/api/tasks/{id}` | مهمة واحدة | 200 · 404 |
| GET | `/api/tasks/completed` | المهام المكتملة | 200 |
| GET | `/api/tasks/overdue` | المهام المتأخرة | 200 |
| POST | `/api/tasks` | إنشاء مهمة | 201 · 400 |
| PUT | `/api/tasks/{id}` | تعديل مهمة | 204 · 400 · 404 |
| PATCH | `/api/tasks/{id}/complete` | إكمال مهمة | 204 · 404 |
| PATCH | `/api/tasks/{id}/notes` | تعديل الملاحظات | 204 · 404 |
| DELETE | `/api/tasks/{id}` | حذف مهمة | 204 · 404 |

لتجربة كل الطلبات، افتح الملف `TaskManagement.Api.http` في Visual Studio واضغط **Send request** فوق كل طلب.

## ماذا تعلمت؟

- **كيف تنتقل ضغطة زر** من المتصفح إلى JavaScript ثم الـ API ثم EF Core حتى تصل إلى SQL Server، ثم تعود.
- **الـ Migrations** تحفظ تاريخ تغييرات قاعدة البيانات، ويجب مراجعتها قبل تطبيقها.
- **الـ DTOs** تفصل شكل قاعدة البيانات عن البيانات التي يراها المستخدم.
- **إضافة خانة واحدة** تمر على كل الطبقات: النموذج، وقاعدة البيانات، والـ DTO، والواجهة.

## ملفات المشروع

| الملف | وظيفته |
|---|---|
| `Program.cs` | تسجيل الخدمات وكل نقاط الـ API |
| `Models/TaskItem.cs` | شكل المهمة في قاعدة البيانات |
| `Data/AppDbContext.cs` | الاتصال بقاعدة البيانات |
| `Dtos/TaskDtos.cs` | الـ DTOs وقواعد التحقق |
| `Migrations/` | تاريخ تغييرات قاعدة البيانات |
| `wwwroot/` | الواجهة: `index.html` و `css/site.css` و `js/app.js` |
| `appsettings.json` | نص الاتصال بقاعدة البيانات |
| `TaskManagement.Api.http` | اختبار الطلبات |

---

<a id="english"></a>

## English

### What is this?

A web app for managing tasks: add, edit, complete and delete them. Data is stored in **SQL Server**, and the page talks to it through an **ASP.NET Core** API.

### Layers

| Layer | Technology | Job |
|---|---|---|
| **Frontend** | HTML, CSS, JavaScript | Shows tasks and sends user requests |
| **API** | ASP.NET Core Minimal API | Receives requests and returns JSON |
| **Data access** | Entity Framework Core | Turns C# into SQL queries |
| **Database** | SQL Server LocalDB | Stores the tasks |

### Features

- Create, read, update and delete tasks.
- Priority for each task: Low, Medium or High.
- Due dates, with overdue tasks highlighted.
- **Task categories:**
  - **Work:** includes the project name.
  - **Study:** includes the subject name.
  - **Other:** no extra details.
- Description and notes for each task.
- Filters: All, Pending, Completed, or by category.
- Input validation in both the page and the API.

### How to run

You need **Visual Studio 2026** with the **ASP.NET and web development** workload, and the **.NET 10 SDK**.

```bash
git clone https://github.com/mo-python50/TaskManagement-dotnet.git
```

1. Open the project in Visual Studio.
2. Open Tools → NuGet Package Manager → Package Manager Console and run:
   ```
   Update-Database
   ```
   This creates the `TaskManagementDb` database.
3. Press **F5**. The app opens in your browser.

The full API table is in the Arabic section above. To try every request, open `TaskManagement.Api.http` in Visual Studio and click **Send request**.

### What I learned

- **How a button click travels** from the browser through JavaScript, the API and EF Core to SQL Server, and back.
- **Migrations** keep a history of database changes, and they should be reviewed before they are applied.
- **DTOs** separate the database shape from what users see.
- **Adding one field** touches every layer: the model, the database, the DTOs and the page.

### Project files

```text
Program.cs                 Services and all API endpoints
Models/TaskItem.cs         The task as stored in the database
Data/AppDbContext.cs       Database connection
Dtos/TaskDtos.cs           DTOs and validation rules
Migrations/                Database change history
wwwroot/                   Frontend: index.html, css/site.css, js/app.js
appsettings.json           Connection string
TaskManagement.Api.http    API test requests
```

---

<p align="center">Built during the <strong>Elm .NET Bootcamp</strong> · مشروع معسكر <strong>Elm .NET</strong></p>
