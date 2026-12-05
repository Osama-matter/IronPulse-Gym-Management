# Gym Management System - خطة الأسبوع

## Overview
ده foundation لنظام Gym Management بـ .NET 9 WinForms وSQL Server. الـ UI skeleton والـ SQL وDbHelper جاهزين؛ كل صاحب task يكمل الـ TODO من غير ما يغيّر ملفات زميله.

## Folder structure
- GymManagement/Forms: frmLogin وfrmMain.
- GymManagement/Screens: كل شاشة UserControl مستقلة.
- GymManagement/DAL/DbHelper.cs: كل database calls.
- GymManagement/Helpers/Theme.cs: الألوان والـ grid/buttons.
- SQL/: scripts من 00 إلى 09.
- doce/Win form UI/: screenshots وHTML reference.

## Setup وتشغيل
1. ثبّت Visual Studio 2022 مع .NET desktop development وSQL Server LocalDB أو Express.
2. غيّر connection string في GymManagement/appsettings.json، مثال: Server=.\\SQLEXPRESS;Database=GymDB;Trusted_Connection=True;TrustServerCertificate=True;.
3. نفّذ scripts بالترتيب: 00، 01، ثم 02 إلى 09.
4. شغّل dotnet restore ثم dotnet build GymManagement.sln.
5. شغّل dotnet run --project GymManagement/GymManagement.csproj.
6. بيانات التجربة: admin / admin123.

## Git workflow والقواعد
- اعمل main ثم develop، وكل task على feature/... أو docs/....
- commit style: feat(members): add member CRUD أو fix(attendance): reject expired subscription.
- PR إلى develop قبل Day 6، وبعد testing PR نهائي إلى main.
- ممنوع inline SQL؛ استخدم DbHelper وSqlParameter وStored Procedures.
- كل call في try/catch، والـ UI يعرض رسالة مفهومة.
- ما تعدلوش ملفات زميل؛ استخدموا Theme.cs للـ shared styling.
- احترموا أسماء controls txt/cmb/dtp/btn/dgv/lbl، والـ delete soft delete، وExpired من EndDate < today.

## C# calling pattern
~~~csharp
DataTable table = DbHelper.GetTable("sp_GetAllMembers",
    new SqlParameter("@Search", txtSearch.Text.Trim()));
int affected = DbHelper.ExecuteNonQuery("sp_DeleteMember",
    new SqlParameter("@MemberID", memberId));
~~~

## T01 - DB tables + seed data

### Goal
الـ schema والـ seed موجودين بالفعل. راجعهم وشغّلهم واختبر الـ constraints.

### Owner / branch / days / depends on
- Owner: أسامة أحمد
- Git branch: feature/db-schema
- Day(s): 1
- Depends on: -

### Files to create/edit
- SQL/00_Database_And_Tables.sql
- SQL/01_Seed_Data.sql

### Step-by-step
1. اعمل checkout للـ branch واعمل pull من develop لو متاح.
2. اقرأ الـ TODO الموجود قبل كتابة code؛ T01 إلى T17 لا تعيد إنشاء الأساس الموجود.
3. نفّذ المطلوب باستخدام SP names النهائية وDbHelper.
4. استخدم try/catch ورسالة واضحة.
5. شغّل targeted test ثم dotnet build.
6. اعمل commit صغير وارفع branch وافتح PR.

### Code skeleton or example
~~~csharp
try
{
    DataTable table = DbHelper.GetTable("sp_GetAllMembers",
        new SqlParameter("@Search", txtSearch.Text.Trim()));
    dgvMembers.DataSource = table;
}
catch (Exception ex)
{
    MessageBox.Show(ex.Message, "Gym Management");
}
~~~

### Validation / business rules
- الحقول المطلوبة ليست فاضية والأرقام positive.
- التزم unique/FK/check وsoft delete، ولا تضع business logic في UI لو مكانه SQL.

### Definition of Done
- [ ] الـ module يستدعي SP الصحيح بــ parameterized SqlParameter.
- [ ] fields/grid تتحدث ورسائل النجاح والفشل ظاهرة.
- [ ] validation وconfirmation وerror handling متغطين.
- [ ] dotnet build يطلع 0 errors والـ PR جاهز.

### Common mistakes to avoid
- لا inline SQL ولا تغيير أسماء SPs.
- لا hard delete ولا تخزين Expired كـ status.
- لا تعدل shared files أو شاشة زميل.
- لا تترك compile errors أو exception خام.

## T02 - Solution + DbHelper

### Goal
الـ solution والـ DbHelper موجودين. راجع connection string وجرّب build.

### Owner / branch / days / depends on
- Owner: أسامة أحمد
- Git branch: feature/project-setup
- Day(s): 1
- Depends on: -

### Files to create/edit
- GymManagement/GymManagement.csproj
- GymManagement/DAL/DbHelper.cs
- GymManagement/appsettings.json

### Step-by-step
1. اعمل checkout للـ branch واعمل pull من develop لو متاح.
2. اقرأ الـ TODO الموجود قبل كتابة code؛ T01 إلى T17 لا تعيد إنشاء الأساس الموجود.
3. نفّذ المطلوب باستخدام SP names النهائية وDbHelper.
4. استخدم try/catch ورسالة واضحة.
5. شغّل targeted test ثم dotnet build.
6. اعمل commit صغير وارفع branch وافتح PR.

### Code skeleton or example
~~~csharp
try
{
    DataTable table = DbHelper.GetTable("sp_GetAllMembers",
        new SqlParameter("@Search", txtSearch.Text.Trim()));
    dgvMembers.DataSource = table;
}
catch (Exception ex)
{
    MessageBox.Show(ex.Message, "Gym Management");
}
~~~

### Validation / business rules
- الحقول المطلوبة ليست فاضية والأرقام positive.
- التزم unique/FK/check وsoft delete، ولا تضع business logic في UI لو مكانه SQL.

### Definition of Done
- [ ] الـ module يستدعي SP الصحيح بــ parameterized SqlParameter.
- [ ] fields/grid تتحدث ورسائل النجاح والفشل ظاهرة.
- [ ] validation وconfirmation وerror handling متغطين.
- [ ] dotnet build يطلع 0 errors والـ PR جاهز.

### Common mistakes to avoid
- لا inline SQL ولا تغيير أسماء SPs.
- لا hard delete ولا تخزين Expired كـ status.
- لا تعدل shared files أو شاشة زميل.
- لا تترك compile errors أو exception خام.

## T03 - UI mockups + shared style

### Goal
الـ skeleton والـ Theme موجودين من screenshots؛ راجع spacing والألوان وخلي التعديلات في Theme.cs.

### Owner / branch / days / depends on
- Owner: إسلام
- Git branch: docs/ui-design
- Day(s): 1
- Depends on: -

### Files to create/edit
- GymManagement/Helpers/Theme.cs
- GymManagement/Screens/*.cs
- doce/Win form UI/

### Step-by-step
1. اعمل checkout للـ branch واعمل pull من develop لو متاح.
2. اقرأ الـ TODO الموجود قبل كتابة code؛ T01 إلى T17 لا تعيد إنشاء الأساس الموجود.
3. نفّذ المطلوب باستخدام SP names النهائية وDbHelper.
4. استخدم try/catch ورسالة واضحة.
5. شغّل targeted test ثم dotnet build.
6. اعمل commit صغير وارفع branch وافتح PR.

### Code skeleton or example
~~~csharp
try
{
    DataTable table = DbHelper.GetTable("sp_GetAllMembers",
        new SqlParameter("@Search", txtSearch.Text.Trim()));
    dgvMembers.DataSource = table;
}
catch (Exception ex)
{
    MessageBox.Show(ex.Message, "Gym Management");
}
~~~

### Validation / business rules
- الحقول المطلوبة ليست فاضية والأرقام positive.
- التزم unique/FK/check وsoft delete، ولا تضع business logic في UI لو مكانه SQL.

### Definition of Done
- [ ] الـ module يستدعي SP الصحيح بــ parameterized SqlParameter.
- [ ] fields/grid تتحدث ورسائل النجاح والفشل ظاهرة.
- [ ] validation وconfirmation وerror handling متغطين.
- [ ] dotnet build يطلع 0 errors والـ PR جاهز.

### Common mistakes to avoid
- لا inline SQL ولا تغيير أسماء SPs.
- لا hard delete ولا تخزين Expired كـ status.
- لا تعدل shared files أو شاشة زميل.
- لا تترك compile errors أو exception خام.

## T04 - Login: sp_Login + frmLogin

### Goal
اربط fields بـ sp_Login، اعرض invalid credentials، واحفظ UserID ثم افتح frmMain.

### Owner / branch / days / depends on
- Owner: أسامة أحمد
- Git branch: feature/auth-login
- Day(s): 2
- Depends on: T01,T02

### Files to create/edit
- SQL/02_Auth_SPs.sql
- GymManagement/Forms/frmLogin.cs

### Step-by-step
1. اعمل checkout للـ branch واعمل pull من develop لو متاح.
2. اقرأ الـ TODO الموجود قبل كتابة code؛ T01 إلى T17 لا تعيد إنشاء الأساس الموجود.
3. نفّذ المطلوب باستخدام SP names النهائية وDbHelper.
4. استخدم try/catch ورسالة واضحة.
5. شغّل targeted test ثم dotnet build.
6. اعمل commit صغير وارفع branch وافتح PR.

### Code skeleton or example
~~~csharp
try
{
    DataTable table = DbHelper.GetTable("sp_GetAllMembers",
        new SqlParameter("@Search", txtSearch.Text.Trim()));
    dgvMembers.DataSource = table;
}
catch (Exception ex)
{
    MessageBox.Show(ex.Message, "Gym Management");
}
~~~

### Validation / business rules
- الحقول المطلوبة ليست فاضية والأرقام positive.
- التزم unique/FK/check وsoft delete، ولا تضع business logic في UI لو مكانه SQL.

### Definition of Done
- [ ] الـ module يستدعي SP الصحيح بــ parameterized SqlParameter.
- [ ] fields/grid تتحدث ورسائل النجاح والفشل ظاهرة.
- [ ] validation وconfirmation وerror handling متغطين.
- [ ] dotnet build يطلع 0 errors والـ PR جاهز.

### Common mistakes to avoid
- لا inline SQL ولا تغيير أسماء SPs.
- لا hard delete ولا تخزين Expired كـ status.
- لا تعدل shared files أو شاشة زميل.
- لا تترك compile errors أو exception خام.

## T05 - frmMain with sidebar navigation

### Goal
الـ sidebar والتنقل والـ Logout شغالين؛ اختبر كل route.

### Owner / branch / days / depends on
- Owner: أسامة أحمد
- Git branch: feature/main-form
- Day(s): 3
- Depends on: T04

### Files to create/edit
- GymManagement/Forms/frmMain.cs

### Step-by-step
1. اعمل checkout للـ branch واعمل pull من develop لو متاح.
2. اقرأ الـ TODO الموجود قبل كتابة code؛ T01 إلى T17 لا تعيد إنشاء الأساس الموجود.
3. نفّذ المطلوب باستخدام SP names النهائية وDbHelper.
4. استخدم try/catch ورسالة واضحة.
5. شغّل targeted test ثم dotnet build.
6. اعمل commit صغير وارفع branch وافتح PR.

### Code skeleton or example
~~~csharp
try
{
    DataTable table = DbHelper.GetTable("sp_GetAllMembers",
        new SqlParameter("@Search", txtSearch.Text.Trim()));
    dgvMembers.DataSource = table;
}
catch (Exception ex)
{
    MessageBox.Show(ex.Message, "Gym Management");
}
~~~

### Validation / business rules
- الحقول المطلوبة ليست فاضية والأرقام positive.
- التزم unique/FK/check وsoft delete، ولا تضع business logic في UI لو مكانه SQL.

### Definition of Done
- [ ] الـ module يستدعي SP الصحيح بــ parameterized SqlParameter.
- [ ] fields/grid تتحدث ورسائل النجاح والفشل ظاهرة.
- [ ] validation وconfirmation وerror handling متغطين.
- [ ] dotnet build يطلع 0 errors والـ PR جاهز.

### Common mistakes to avoid
- لا inline SQL ولا تغيير أسماء SPs.
- لا hard delete ولا تخزين Expired كـ status.
- لا تعدل shared files أو شاشة زميل.
- لا تترك compile errors أو exception خام.

## T06 - Members SPs

### Goal
الـ SPs موجودة؛ اختبر duplicate phone وsoft delete وsearch.

### Owner / branch / days / depends on
- Owner: أسامة ممدوح
- Git branch: feature/members-sp
- Day(s): 2
- Depends on: T01

### Files to create/edit
- SQL/03_Members_SPs.sql

### Step-by-step
1. اعمل checkout للـ branch واعمل pull من develop لو متاح.
2. اقرأ الـ TODO الموجود قبل كتابة code؛ T01 إلى T17 لا تعيد إنشاء الأساس الموجود.
3. نفّذ المطلوب باستخدام SP names النهائية وDbHelper.
4. استخدم try/catch ورسالة واضحة.
5. شغّل targeted test ثم dotnet build.
6. اعمل commit صغير وارفع branch وافتح PR.

### Code skeleton or example
~~~csharp
try
{
    DataTable table = DbHelper.GetTable("sp_GetAllMembers",
        new SqlParameter("@Search", txtSearch.Text.Trim()));
    dgvMembers.DataSource = table;
}
catch (Exception ex)
{
    MessageBox.Show(ex.Message, "Gym Management");
}
~~~

### Validation / business rules
- الحقول المطلوبة ليست فاضية والأرقام positive.
- التزم unique/FK/check وsoft delete، ولا تضع business logic في UI لو مكانه SQL.

### Definition of Done
- [ ] الـ module يستدعي SP الصحيح بــ parameterized SqlParameter.
- [ ] fields/grid تتحدث ورسائل النجاح والفشل ظاهرة.
- [ ] validation وconfirmation وerror handling متغطين.
- [ ] dotnet build يطلع 0 errors والـ PR جاهز.

### Common mistakes to avoid
- لا inline SQL ولا تغيير أسماء SPs.
- لا hard delete ولا تخزين Expired كـ status.
- لا تعدل shared files أو شاشة زميل.
- لا تترك compile errors أو exception خام.

## T07 - ucMembers CRUD + search + validation

### Goal
اربط TODOs بـ DbHelper، grid binding، validation وconfirmation.

### Owner / branch / days / depends on
- Owner: أسامة ممدوح
- Git branch: feature/members-ui
- Day(s): 3-4
- Depends on: T02,T06

### Files to create/edit
- GymManagement/Screens/ucMembers.cs

### Step-by-step
1. اعمل checkout للـ branch واعمل pull من develop لو متاح.
2. اقرأ الـ TODO الموجود قبل كتابة code؛ T01 إلى T17 لا تعيد إنشاء الأساس الموجود.
3. نفّذ المطلوب باستخدام SP names النهائية وDbHelper.
4. استخدم try/catch ورسالة واضحة.
5. شغّل targeted test ثم dotnet build.
6. اعمل commit صغير وارفع branch وافتح PR.

### Code skeleton or example
~~~csharp
try
{
    DataTable table = DbHelper.GetTable("sp_GetAllMembers",
        new SqlParameter("@Search", txtSearch.Text.Trim()));
    dgvMembers.DataSource = table;
}
catch (Exception ex)
{
    MessageBox.Show(ex.Message, "Gym Management");
}
~~~

### Validation / business rules
- الحقول المطلوبة ليست فاضية والأرقام positive.
- التزم unique/FK/check وsoft delete، ولا تضع business logic في UI لو مكانه SQL.

### Definition of Done
- [ ] الـ module يستدعي SP الصحيح بــ parameterized SqlParameter.
- [ ] fields/grid تتحدث ورسائل النجاح والفشل ظاهرة.
- [ ] validation وconfirmation وerror handling متغطين.
- [ ] dotnet build يطلع 0 errors والـ PR جاهز.

### Common mistakes to avoid
- لا inline SQL ولا تغيير أسماء SPs.
- لا hard delete ولا تخزين Expired كـ status.
- لا تعدل shared files أو شاشة زميل.
- لا تترك compile errors أو exception خام.

## T08 - Plans SPs + ucPlans

### Goal
الـ SPs والـ UI موجودين؛ اربط CRUD وامنع zero/negative.

### Owner / branch / days / depends on
- Owner: إسلام
- Git branch: feature/plans
- Day(s): 2-3
- Depends on: T01,T02

### Files to create/edit
- SQL/04_Plans_SPs.sql
- GymManagement/Screens/ucPlans.cs

### Step-by-step
1. اعمل checkout للـ branch واعمل pull من develop لو متاح.
2. اقرأ الـ TODO الموجود قبل كتابة code؛ T01 إلى T17 لا تعيد إنشاء الأساس الموجود.
3. نفّذ المطلوب باستخدام SP names النهائية وDbHelper.
4. استخدم try/catch ورسالة واضحة.
5. شغّل targeted test ثم dotnet build.
6. اعمل commit صغير وارفع branch وافتح PR.

### Code skeleton or example
~~~csharp
try
{
    DataTable table = DbHelper.GetTable("sp_GetAllMembers",
        new SqlParameter("@Search", txtSearch.Text.Trim()));
    dgvMembers.DataSource = table;
}
catch (Exception ex)
{
    MessageBox.Show(ex.Message, "Gym Management");
}
~~~

### Validation / business rules
- الحقول المطلوبة ليست فاضية والأرقام positive.
- التزم unique/FK/check وsoft delete، ولا تضع business logic في UI لو مكانه SQL.

### Definition of Done
- [ ] الـ module يستدعي SP الصحيح بــ parameterized SqlParameter.
- [ ] fields/grid تتحدث ورسائل النجاح والفشل ظاهرة.
- [ ] validation وconfirmation وerror handling متغطين.
- [ ] dotnet build يطلع 0 errors والـ PR جاهز.

### Common mistakes to avoid
- لا inline SQL ولا تغيير أسماء SPs.
- لا hard delete ولا تخزين Expired كـ status.
- لا تعدل shared files أو شاشة زميل.
- لا تترك compile errors أو exception خام.

## T09 - Subscriptions SPs

### Goal
الـ SPs موجودة؛ اختبر EndDate من DurationDays ورفض inactive.

### Owner / branch / days / depends on
- Owner: أسامة أمير
- Git branch: feature/subscriptions-sp
- Day(s): 2-3
- Depends on: T01

### Files to create/edit
- SQL/05_Subscriptions_SPs.sql

### Step-by-step
1. اعمل checkout للـ branch واعمل pull من develop لو متاح.
2. اقرأ الـ TODO الموجود قبل كتابة code؛ T01 إلى T17 لا تعيد إنشاء الأساس الموجود.
3. نفّذ المطلوب باستخدام SP names النهائية وDbHelper.
4. استخدم try/catch ورسالة واضحة.
5. شغّل targeted test ثم dotnet build.
6. اعمل commit صغير وارفع branch وافتح PR.

### Code skeleton or example
~~~csharp
try
{
    DataTable table = DbHelper.GetTable("sp_GetAllMembers",
        new SqlParameter("@Search", txtSearch.Text.Trim()));
    dgvMembers.DataSource = table;
}
catch (Exception ex)
{
    MessageBox.Show(ex.Message, "Gym Management");
}
~~~

### Validation / business rules
- الحقول المطلوبة ليست فاضية والأرقام positive.
- التزم unique/FK/check وsoft delete، ولا تضع business logic في UI لو مكانه SQL.

### Definition of Done
- [ ] الـ module يستدعي SP الصحيح بــ parameterized SqlParameter.
- [ ] fields/grid تتحدث ورسائل النجاح والفشل ظاهرة.
- [ ] validation وconfirmation وerror handling متغطين.
- [ ] dotnet build يطلع 0 errors والـ PR جاهز.

### Common mistakes to avoid
- لا inline SQL ولا تغيير أسماء SPs.
- لا hard delete ولا تخزين Expired كـ status.
- لا تعدل shared files أو شاشة زميل.
- لا تترك compile errors أو exception خام.

## T10 - ucSubscriptions

### Goal
حمّل members/plans، اربط add/cancel/grid، واعرض Expired محسوب.

### Owner / branch / days / depends on
- Owner: أسامة أمير
- Git branch: feature/subscriptions-ui
- Day(s): 4
- Depends on: T06,T08,T09

### Files to create/edit
- GymManagement/Screens/ucSubscriptions.cs

### Step-by-step
1. اعمل checkout للـ branch واعمل pull من develop لو متاح.
2. اقرأ الـ TODO الموجود قبل كتابة code؛ T01 إلى T17 لا تعيد إنشاء الأساس الموجود.
3. نفّذ المطلوب باستخدام SP names النهائية وDbHelper.
4. استخدم try/catch ورسالة واضحة.
5. شغّل targeted test ثم dotnet build.
6. اعمل commit صغير وارفع branch وافتح PR.

### Code skeleton or example
~~~csharp
try
{
    DataTable table = DbHelper.GetTable("sp_GetAllMembers",
        new SqlParameter("@Search", txtSearch.Text.Trim()));
    dgvMembers.DataSource = table;
}
catch (Exception ex)
{
    MessageBox.Show(ex.Message, "Gym Management");
}
~~~

### Validation / business rules
- الحقول المطلوبة ليست فاضية والأرقام positive.
- التزم unique/FK/check وsoft delete، ولا تضع business logic في UI لو مكانه SQL.

### Definition of Done
- [ ] الـ module يستدعي SP الصحيح بــ parameterized SqlParameter.
- [ ] fields/grid تتحدث ورسائل النجاح والفشل ظاهرة.
- [ ] validation وconfirmation وerror handling متغطين.
- [ ] dotnet build يطلع 0 errors والـ PR جاهز.

### Common mistakes to avoid
- لا inline SQL ولا تغيير أسماء SPs.
- لا hard delete ولا تخزين Expired كـ status.
- لا تعدل shared files أو شاشة زميل.
- لا تترك compile errors أو exception خام.

## T11 - Payments SPs

### Goal
الـ SPs موجودة؛ اختبر amount وmethod وFKs.

### Owner / branch / days / depends on
- Owner: أسامة أمير
- Git branch: feature/payments-sp
- Day(s): 4
- Depends on: T09

### Files to create/edit
- SQL/06_Payments_SPs.sql

### Step-by-step
1. اعمل checkout للـ branch واعمل pull من develop لو متاح.
2. اقرأ الـ TODO الموجود قبل كتابة code؛ T01 إلى T17 لا تعيد إنشاء الأساس الموجود.
3. نفّذ المطلوب باستخدام SP names النهائية وDbHelper.
4. استخدم try/catch ورسالة واضحة.
5. شغّل targeted test ثم dotnet build.
6. اعمل commit صغير وارفع branch وافتح PR.

### Code skeleton or example
~~~csharp
try
{
    DataTable table = DbHelper.GetTable("sp_GetAllMembers",
        new SqlParameter("@Search", txtSearch.Text.Trim()));
    dgvMembers.DataSource = table;
}
catch (Exception ex)
{
    MessageBox.Show(ex.Message, "Gym Management");
}
~~~

### Validation / business rules
- الحقول المطلوبة ليست فاضية والأرقام positive.
- التزم unique/FK/check وsoft delete، ولا تضع business logic في UI لو مكانه SQL.

### Definition of Done
- [ ] الـ module يستدعي SP الصحيح بــ parameterized SqlParameter.
- [ ] fields/grid تتحدث ورسائل النجاح والفشل ظاهرة.
- [ ] validation وconfirmation وerror handling متغطين.
- [ ] dotnet build يطلع 0 errors والـ PR جاهز.

### Common mistakes to avoid
- لا inline SQL ولا تغيير أسماء SPs.
- لا hard delete ولا تخزين Expired كـ status.
- لا تعدل shared files أو شاشة زميل.
- لا تترك compile errors أو exception خام.

## T12 - ucPayments (+ optional receipt printing)

### Goal
اربط form/grid، استخدم UserID، والـ receipt اختياري.

### Owner / branch / days / depends on
- Owner: أسامة أمير
- Git branch: feature/payments-ui
- Day(s): 5
- Depends on: T11

### Files to create/edit
- GymManagement/Screens/ucPayments.cs

### Step-by-step
1. اعمل checkout للـ branch واعمل pull من develop لو متاح.
2. اقرأ الـ TODO الموجود قبل كتابة code؛ T01 إلى T17 لا تعيد إنشاء الأساس الموجود.
3. نفّذ المطلوب باستخدام SP names النهائية وDbHelper.
4. استخدم try/catch ورسالة واضحة.
5. شغّل targeted test ثم dotnet build.
6. اعمل commit صغير وارفع branch وافتح PR.

### Code skeleton or example
~~~csharp
try
{
    DataTable table = DbHelper.GetTable("sp_GetAllMembers",
        new SqlParameter("@Search", txtSearch.Text.Trim()));
    dgvMembers.DataSource = table;
}
catch (Exception ex)
{
    MessageBox.Show(ex.Message, "Gym Management");
}
~~~

### Validation / business rules
- الحقول المطلوبة ليست فاضية والأرقام positive.
- التزم unique/FK/check وsoft delete، ولا تضع business logic في UI لو مكانه SQL.

### Definition of Done
- [ ] الـ module يستدعي SP الصحيح بــ parameterized SqlParameter.
- [ ] fields/grid تتحدث ورسائل النجاح والفشل ظاهرة.
- [ ] validation وconfirmation وerror handling متغطين.
- [ ] dotnet build يطلع 0 errors والـ PR جاهز.

### Common mistakes to avoid
- لا inline SQL ولا تغيير أسماء SPs.
- لا hard delete ولا تخزين Expired كـ status.
- لا تعدل shared files أو شاشة زميل.
- لا تترك compile errors أو exception خام.

## T13 - Trainers SPs + ucTrainers

### Goal
الـ SPs والـ skeleton موجودين؛ اربط CRUD وsoft delete.

### Owner / branch / days / depends on
- Owner: أحمد محمد
- Git branch: feature/trainers
- Day(s): 2-3
- Depends on: T01,T02

### Files to create/edit
- SQL/07_Trainers_SPs.sql
- GymManagement/Screens/ucTrainers.cs

### Step-by-step
1. اعمل checkout للـ branch واعمل pull من develop لو متاح.
2. اقرأ الـ TODO الموجود قبل كتابة code؛ T01 إلى T17 لا تعيد إنشاء الأساس الموجود.
3. نفّذ المطلوب باستخدام SP names النهائية وDbHelper.
4. استخدم try/catch ورسالة واضحة.
5. شغّل targeted test ثم dotnet build.
6. اعمل commit صغير وارفع branch وافتح PR.

### Code skeleton or example
~~~csharp
try
{
    DataTable table = DbHelper.GetTable("sp_GetAllMembers",
        new SqlParameter("@Search", txtSearch.Text.Trim()));
    dgvMembers.DataSource = table;
}
catch (Exception ex)
{
    MessageBox.Show(ex.Message, "Gym Management");
}
~~~

### Validation / business rules
- الحقول المطلوبة ليست فاضية والأرقام positive.
- التزم unique/FK/check وsoft delete، ولا تضع business logic في UI لو مكانه SQL.

### Definition of Done
- [ ] الـ module يستدعي SP الصحيح بــ parameterized SqlParameter.
- [ ] fields/grid تتحدث ورسائل النجاح والفشل ظاهرة.
- [ ] validation وconfirmation وerror handling متغطين.
- [ ] dotnet build يطلع 0 errors والـ PR جاهز.

### Common mistakes to avoid
- لا inline SQL ولا تغيير أسماء SPs.
- لا hard delete ولا تخزين Expired كـ status.
- لا تعدل shared files أو شاشة زميل.
- لا تترك compile errors أو exception خام.

## T14 - Attendance SPs

### Goal
الـ SPs موجودة؛ اختبر رفض check-in بدون active non-expired.

### Owner / branch / days / depends on
- Owner: أحمد محمد
- Git branch: feature/attendance-sp
- Day(s): 4
- Depends on: T09

### Files to create/edit
- SQL/08_Attendance_SPs.sql

### Step-by-step
1. اعمل checkout للـ branch واعمل pull من develop لو متاح.
2. اقرأ الـ TODO الموجود قبل كتابة code؛ T01 إلى T17 لا تعيد إنشاء الأساس الموجود.
3. نفّذ المطلوب باستخدام SP names النهائية وDbHelper.
4. استخدم try/catch ورسالة واضحة.
5. شغّل targeted test ثم dotnet build.
6. اعمل commit صغير وارفع branch وافتح PR.

### Code skeleton or example
~~~csharp
try
{
    DataTable table = DbHelper.GetTable("sp_GetAllMembers",
        new SqlParameter("@Search", txtSearch.Text.Trim()));
    dgvMembers.DataSource = table;
}
catch (Exception ex)
{
    MessageBox.Show(ex.Message, "Gym Management");
}
~~~

### Validation / business rules
- الحقول المطلوبة ليست فاضية والأرقام positive.
- التزم unique/FK/check وsoft delete، ولا تضع business logic في UI لو مكانه SQL.

### Definition of Done
- [ ] الـ module يستدعي SP الصحيح بــ parameterized SqlParameter.
- [ ] fields/grid تتحدث ورسائل النجاح والفشل ظاهرة.
- [ ] validation وconfirmation وerror handling متغطين.
- [ ] dotnet build يطلع 0 errors والـ PR جاهز.

### Common mistakes to avoid
- لا inline SQL ولا تغيير أسماء SPs.
- لا hard delete ولا تخزين Expired كـ status.
- لا تعدل shared files أو شاشة زميل.
- لا تترك compile errors أو exception خام.

## T15 - ucAttendance

### Goal
اربط combo/check-in/today grid واعرض THROW message.

### Owner / branch / days / depends on
- Owner: أحمد محمد
- Git branch: feature/attendance-ui
- Day(s): 5
- Depends on: T14

### Files to create/edit
- GymManagement/Screens/ucAttendance.cs

### Step-by-step
1. اعمل checkout للـ branch واعمل pull من develop لو متاح.
2. اقرأ الـ TODO الموجود قبل كتابة code؛ T01 إلى T17 لا تعيد إنشاء الأساس الموجود.
3. نفّذ المطلوب باستخدام SP names النهائية وDbHelper.
4. استخدم try/catch ورسالة واضحة.
5. شغّل targeted test ثم dotnet build.
6. اعمل commit صغير وارفع branch وافتح PR.

### Code skeleton or example
~~~csharp
try
{
    DataTable table = DbHelper.GetTable("sp_GetAllMembers",
        new SqlParameter("@Search", txtSearch.Text.Trim()));
    dgvMembers.DataSource = table;
}
catch (Exception ex)
{
    MessageBox.Show(ex.Message, "Gym Management");
}
~~~

### Validation / business rules
- الحقول المطلوبة ليست فاضية والأرقام positive.
- التزم unique/FK/check وsoft delete، ولا تضع business logic في UI لو مكانه SQL.

### Definition of Done
- [ ] الـ module يستدعي SP الصحيح بــ parameterized SqlParameter.
- [ ] fields/grid تتحدث ورسائل النجاح والفشل ظاهرة.
- [ ] validation وconfirmation وerror handling متغطين.
- [ ] dotnet build يطلع 0 errors والـ PR جاهز.

### Common mistakes to avoid
- لا inline SQL ولا تغيير أسماء SPs.
- لا hard delete ولا تخزين Expired كـ status.
- لا تعدل shared files أو شاشة زميل.
- لا تترك compile errors أو exception خام.

## T16 - Dashboard SPs

### Goal
الـ SPs موجودة؛ اختبر counts وexpiring وrevenue.

### Owner / branch / days / depends on
- Owner: أسامة ممدوح
- Git branch: feature/dashboard-sp
- Day(s): 5
- Depends on: T09,T11,T14

### Files to create/edit
- SQL/09_Dashboard_SPs.sql

### Step-by-step
1. اعمل checkout للـ branch واعمل pull من develop لو متاح.
2. اقرأ الـ TODO الموجود قبل كتابة code؛ T01 إلى T17 لا تعيد إنشاء الأساس الموجود.
3. نفّذ المطلوب باستخدام SP names النهائية وDbHelper.
4. استخدم try/catch ورسالة واضحة.
5. شغّل targeted test ثم dotnet build.
6. اعمل commit صغير وارفع branch وافتح PR.

### Code skeleton or example
~~~csharp
try
{
    DataTable table = DbHelper.GetTable("sp_GetAllMembers",
        new SqlParameter("@Search", txtSearch.Text.Trim()));
    dgvMembers.DataSource = table;
}
catch (Exception ex)
{
    MessageBox.Show(ex.Message, "Gym Management");
}
~~~

### Validation / business rules
- الحقول المطلوبة ليست فاضية والأرقام positive.
- التزم unique/FK/check وsoft delete، ولا تضع business logic في UI لو مكانه SQL.

### Definition of Done
- [ ] الـ module يستدعي SP الصحيح بــ parameterized SqlParameter.
- [ ] fields/grid تتحدث ورسائل النجاح والفشل ظاهرة.
- [ ] validation وconfirmation وerror handling متغطين.
- [ ] dotnet build يطلع 0 errors والـ PR جاهز.

### Common mistakes to avoid
- لا inline SQL ولا تغيير أسماء SPs.
- لا hard delete ولا تخزين Expired كـ status.
- لا تعدل shared files أو شاشة زميل.
- لا تترك compile errors أو exception خام.

## T17 - ucDashboard (4 cards, expiring table, optional chart)

### Goal
الـ cards/grid/Chart موجودين؛ اربطهم بالـ SPs.

### Owner / branch / days / depends on
- Owner: أسامة ممدوح
- Git branch: feature/dashboard-ui
- Day(s): 5-6
- Depends on: T16

### Files to create/edit
- GymManagement/Screens/ucDashboard.cs

### Step-by-step
1. اعمل checkout للـ branch واعمل pull من develop لو متاح.
2. اقرأ الـ TODO الموجود قبل كتابة code؛ T01 إلى T17 لا تعيد إنشاء الأساس الموجود.
3. نفّذ المطلوب باستخدام SP names النهائية وDbHelper.
4. استخدم try/catch ورسالة واضحة.
5. شغّل targeted test ثم dotnet build.
6. اعمل commit صغير وارفع branch وافتح PR.

### Code skeleton or example
~~~csharp
try
{
    DataTable table = DbHelper.GetTable("sp_GetAllMembers",
        new SqlParameter("@Search", txtSearch.Text.Trim()));
    dgvMembers.DataSource = table;
}
catch (Exception ex)
{
    MessageBox.Show(ex.Message, "Gym Management");
}
~~~

### Validation / business rules
- الحقول المطلوبة ليست فاضية والأرقام positive.
- التزم unique/FK/check وsoft delete، ولا تضع business logic في UI لو مكانه SQL.

### Definition of Done
- [ ] الـ module يستدعي SP الصحيح بــ parameterized SqlParameter.
- [ ] fields/grid تتحدث ورسائل النجاح والفشل ظاهرة.
- [ ] validation وconfirmation وerror handling متغطين.
- [ ] dotnet build يطلع 0 errors والـ PR جاهز.

### Common mistakes to avoid
- لا inline SQL ولا تغيير أسماء SPs.
- لا hard delete ولا تخزين Expired كـ status.
- لا تعدل shared files أو شاشة زميل.
- لا تترك compile errors أو exception خام.

## T18 - Merge all branches into develop, wire everything

### Goal
اعمل merge، حل conflicts في ملفات منفصلة، ثم wire session/error handling.

### Owner / branch / days / depends on
- Owner: أسامة أحمد
- Git branch: develop
- Day(s): 6
- Depends on: T01-T17

### Files to create/edit
- كل الملفات

### Step-by-step
1. اعمل checkout للـ branch واعمل pull من develop لو متاح.
2. اقرأ الـ TODO الموجود قبل كتابة code؛ T01 إلى T17 لا تعيد إنشاء الأساس الموجود.
3. نفّذ المطلوب باستخدام SP names النهائية وDbHelper.
4. استخدم try/catch ورسالة واضحة.
5. شغّل targeted test ثم dotnet build.
6. اعمل commit صغير وارفع branch وافتح PR.

### Code skeleton or example
~~~csharp
try
{
    DataTable table = DbHelper.GetTable("sp_GetAllMembers",
        new SqlParameter("@Search", txtSearch.Text.Trim()));
    dgvMembers.DataSource = table;
}
catch (Exception ex)
{
    MessageBox.Show(ex.Message, "Gym Management");
}
~~~

### Validation / business rules
- الحقول المطلوبة ليست فاضية والأرقام positive.
- التزم unique/FK/check وsoft delete، ولا تضع business logic في UI لو مكانه SQL.

### Definition of Done
- [ ] الـ module يستدعي SP الصحيح بــ parameterized SqlParameter.
- [ ] fields/grid تتحدث ورسائل النجاح والفشل ظاهرة.
- [ ] validation وconfirmation وerror handling متغطين.
- [ ] dotnet build يطلع 0 errors والـ PR جاهز.

### Common mistakes to avoid
- لا inline SQL ولا تغيير أسماء SPs.
- لا hard delete ولا تخزين Expired كـ status.
- لا تعدل shared files أو شاشة زميل.
- لا تترك compile errors أو exception خام.

## T19 - Test all screens, bug list

### Goal
اختبر happy path والـ validation والـ soft delete والـ expired، وسجل bugs.

### Owner / branch / days / depends on
- Owner: إسلام
- Git branch: docs/testing
- Day(s): 6
- Depends on: T18

### Files to create/edit
- TASKS.md
- README.md
- docs/bug-list.md

### Step-by-step
1. اعمل checkout للـ branch واعمل pull من develop لو متاح.
2. اقرأ الـ TODO الموجود قبل كتابة code؛ T01 إلى T17 لا تعيد إنشاء الأساس الموجود.
3. نفّذ المطلوب باستخدام SP names النهائية وDbHelper.
4. استخدم try/catch ورسالة واضحة.
5. شغّل targeted test ثم dotnet build.
6. اعمل commit صغير وارفع branch وافتح PR.

### Code skeleton or example
~~~csharp
try
{
    DataTable table = DbHelper.GetTable("sp_GetAllMembers",
        new SqlParameter("@Search", txtSearch.Text.Trim()));
    dgvMembers.DataSource = table;
}
catch (Exception ex)
{
    MessageBox.Show(ex.Message, "Gym Management");
}
~~~

### Validation / business rules
- الحقول المطلوبة ليست فاضية والأرقام positive.
- التزم unique/FK/check وsoft delete، ولا تضع business logic في UI لو مكانه SQL.

### Definition of Done
- [ ] الـ module يستدعي SP الصحيح بــ parameterized SqlParameter.
- [ ] fields/grid تتحدث ورسائل النجاح والفشل ظاهرة.
- [ ] validation وconfirmation وerror handling متغطين.
- [ ] dotnet build يطلع 0 errors والـ PR جاهز.

### Common mistakes to avoid
- لا inline SQL ولا تغيير أسماء SPs.
- لا hard delete ولا تخزين Expired كـ status.
- لا تعدل shared files أو شاشة زميل.
- لا تترك compile errors أو exception خام.

## T20 - Final delivery: DB backup, README, slides

### Goal
اعمل backup وراجع README وحضّر slides.

### Owner / branch / days / depends on
- Owner: إسلام
- Git branch: docs/final-delivery
- Day(s): 7
- Depends on: T19

### Files to create/edit
- README.md
- SQL/*.sql
- docs/

### Step-by-step
1. اعمل checkout للـ branch واعمل pull من develop لو متاح.
2. اقرأ الـ TODO الموجود قبل كتابة code؛ T01 إلى T17 لا تعيد إنشاء الأساس الموجود.
3. نفّذ المطلوب باستخدام SP names النهائية وDbHelper.
4. استخدم try/catch ورسالة واضحة.
5. شغّل targeted test ثم dotnet build.
6. اعمل commit صغير وارفع branch وافتح PR.

### Code skeleton or example
~~~csharp
try
{
    DataTable table = DbHelper.GetTable("sp_GetAllMembers",
        new SqlParameter("@Search", txtSearch.Text.Trim()));
    dgvMembers.DataSource = table;
}
catch (Exception ex)
{
    MessageBox.Show(ex.Message, "Gym Management");
}
~~~

### Validation / business rules
- الحقول المطلوبة ليست فاضية والأرقام positive.
- التزم unique/FK/check وsoft delete، ولا تضع business logic في UI لو مكانه SQL.

### Definition of Done
- [ ] الـ module يستدعي SP الصحيح بــ parameterized SqlParameter.
- [ ] fields/grid تتحدث ورسائل النجاح والفشل ظاهرة.
- [ ] validation وconfirmation وerror handling متغطين.
- [ ] dotnet build يطلع 0 errors والـ PR جاهز.

### Common mistakes to avoid
- لا inline SQL ولا تغيير أسماء SPs.
- لا hard delete ولا تخزين Expired كـ status.
- لا تعدل shared files أو شاشة زميل.
- لا تترك compile errors أو exception خام.

## T21 - Final bug fixes, merge to main

### Goal
اقفل bugs واعمل clean build وPR إلى main وtag.

### Owner / branch / days / depends on
- Owner: أسامة أحمد
- Git branch: release/v1.0
- Day(s): 7
- Depends on: T19

### Files to create/edit
- كل الملفات

### Step-by-step
1. اعمل checkout للـ branch واعمل pull من develop لو متاح.
2. اقرأ الـ TODO الموجود قبل كتابة code؛ T01 إلى T17 لا تعيد إنشاء الأساس الموجود.
3. نفّذ المطلوب باستخدام SP names النهائية وDbHelper.
4. استخدم try/catch ورسالة واضحة.
5. شغّل targeted test ثم dotnet build.
6. اعمل commit صغير وارفع branch وافتح PR.

### Code skeleton or example
~~~csharp
try
{
    DataTable table = DbHelper.GetTable("sp_GetAllMembers",
        new SqlParameter("@Search", txtSearch.Text.Trim()));
    dgvMembers.DataSource = table;
}
catch (Exception ex)
{
    MessageBox.Show(ex.Message, "Gym Management");
}
~~~

### Validation / business rules
- الحقول المطلوبة ليست فاضية والأرقام positive.
- التزم unique/FK/check وsoft delete، ولا تضع business logic في UI لو مكانه SQL.

### Definition of Done
- [ ] الـ module يستدعي SP الصحيح بــ parameterized SqlParameter.
- [ ] fields/grid تتحدث ورسائل النجاح والفشل ظاهرة.
- [ ] validation وconfirmation وerror handling متغطين.
- [ ] dotnet build يطلع 0 errors والـ PR جاهز.

### Common mistakes to avoid
- لا inline SQL ولا تغيير أسماء SPs.
- لا hard delete ولا تخزين Expired كـ status.
- لا تعدل shared files أو شاشة زميل.
- لا تترك compile errors أو exception خام.

