# Task Management — حل معسكر Elm .NET كاملًا (الأقسام 1 + 2 + 3 + كل التحديات)

## ماذا يحتوي؟
| الملف | القسم |
|---|---|
| `Models/TaskItem.cs` | القسم 1 + تحدي DueDate + MaxLength(200) + التحدي النهائي Description |
| `Data/AppDbContext.cs` | القسم 1 |
| `Dtos/TaskDtos.cs` | القسم 2: TaskDto, CreateTaskDto, UpdateTaskDto + التحقق |
| `Program.cs` | القسم 2 (كل الـ Endpoints) + القسم 3 (الملفات الثابتة) |
| `appsettings.json` | نص الاتصال |
| `TaskManagement.Api.http` | اختبار كل الطلبات |
| `wwwroot/` | القسم 3: index.html + css/site.css + js/app.js |

## خطوات النقل إلى مشروعك
1. أوقف المشروع (Shift + F5).
2. انسخ الملفات فوق ملفاتك بنفس المسارات:
   - استبدل `Models/TaskItem.cs` و `Data/AppDbContext.cs` و `Program.cs` و `appsettings.json`.
   - أنشئ مجلد `Dtos` وضع فيه `TaskDtos.cs`.
   - أنشئ مجلد `wwwroot` (داخل المشروع، بجانب Program.cs) وضع فيه index.html ومجلدي css و js.
   - في `TaskManagement.Api.http`: احتفظ بأول سطر من ملفك (فيه منفذك)، وانسخ الباقي.
3. **لا تحذف مجلد Migrations.**
4. افتح Package Manager Console (Default project: TaskManagement.Api) ونفّذ:
   ```
   Add-Migration AddCategoryNotesDescription
   Update-Database
   ```
5. Ctrl + Shift + B (يجب 0 أخطاء)، ثم F5.
6. افتح عنوان المشروع في المتصفح (مثل https://localhost:7xxx/) فتظهر الواجهة.

## الـ Endpoints
| Method | Route | يرجع |
|---|---|---|
| GET | /api/tasks  (اختياري ?priority=High و ?category=Study و ?done=true) | 200 |
| GET | /api/tasks/completed | 200 |
| GET | /api/tasks/overdue | 200 |
| GET | /api/tasks/{id} | 200 / 404 |
| POST | /api/tasks | 201 / 400 |
| PUT | /api/tasks/{id} | 204 / 404 / 400 |
| PATCH | /api/tasks/{id}/complete | 204 / 404 |
| PATCH | /api/tasks/{id}/notes | 204 / 404 |
| DELETE | /api/tasks/{id} | 204 / 404 |

## التحديات المنجزة
- القسم 1: DueDate + المهام المتأخرة + MaxLength(200)
- القسم 2: /completed + فلترة ?priority + PATCH complete + رفض الأولويات غير الصحيحة
- القسم 3: Description في كل الطبقات + المستويات 1 (فلترة) و2 (أولوية) و3 (تاريخ وتمييز المتأخر) و4 (تحقق) و5 (تصميم)
- إضافة خاصة: التصنيف (Work + اسم المشروع / Study + اسم المادة / Other) والملاحظات Notes
- (اختياري لم يُنفّذ: جدول Category لأنه يغيّر شكل قاعدة البيانات أكثر)
