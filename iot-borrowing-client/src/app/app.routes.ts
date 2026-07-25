import { Routes } from '@angular/router';
import { Login } from './features/auth/login/login';
import { RegisterComponent } from './features/auth/register/register';
import { EquipmentComponent } from './features/staff/equipment-list/equipment-list';
import { MainLayoutComponent } from './core/layouts/main-layout/main-layout';
import { StaffLayoutComponent } from './core/layouts/staff-layout/staff-layout';
import { UserManagement } from './features/staff/user-management/user-management';
import { BorrowHistoryComponent } from './features/student/borrow-history/borrow-history';
import { RequestManagementComponent } from './features/staff/request-management/request-management';
import { DashboardComponent } from './features/staff/dashboard/dashboard';
import { AdminLayoutComponent } from './core/layouts/admin-layout/admin-layout';
import { TeacherLayoutComponent } from './core/layouts/teacher-layout/teacher-layout';
import { EquipmentListComponent as StudentEquipmentListComponent } from './features/student/equipment-list/equipment-list';
import { BorrowRequestComponent as StudentBorrowRequestComponent } from './features/student/borrow-request/borrow-request';
import { EquipmentListComponent as TeacherEquipmentListComponent } from './features/teacher/equipment-list/equipment-list';
import { BorrowRequestPersonalComponent as TeacherBorrowRequestPersonalComponent } from './features/teacher/borrow-request-personal/borrow-request-personal';
import { BorrowRequestClassComponent as TeacherBorrowRequestClassComponent } from './features/teacher/borrow-request-class/borrow-request-class';

import { AdminDashboardComponent } from './features/admin/dashboard/admin-dashboard';
import { AdminUserManagement } from './features/admin/user-management/admin-user-management';
import { AdminEquipmentComponent } from './features/admin/equipment-management/admin-equipment';
import { AdminCategoryComponent } from './features/admin/category-management/admin-category';
import { AdminEquipmentTypeComponent } from './features/admin/equipment-type-management/admin-equipment-type';
import { ClassManagementComponent } from './features/admin/class-management/class-management';
import { UserProfileComponent } from './features/shared/profile/profile';

export const appRoutes: Routes = [
    { path: 'login', component: Login },
    { path: 'register', component: RegisterComponent },

    {
        path: 'student',
        component: MainLayoutComponent,
        children: [
            { path: 'equipment-list', component: StudentEquipmentListComponent },
            { path: 'borrow-request', component: StudentBorrowRequestComponent },
            { path: 'history', component: BorrowHistoryComponent },
            { path: 'profile', component: UserProfileComponent },
            { path: '', redirectTo: 'equipment-list', pathMatch: 'full' }
        ]
    },
    {
        path: 'staff',
        component: StaffLayoutComponent,
        children: [
            { path: 'dashboard', component: DashboardComponent },
            { path: 'equipment', component: EquipmentComponent },
            { path: 'requests', component: RequestManagementComponent },
            { path: 'users', component: UserManagement },
            { path: '', redirectTo: 'dashboard', pathMatch: 'full' }
        ]
    },

    {
        path: 'admin',
        component: AdminLayoutComponent,
        children: [
            { path: 'dashboard', component: AdminDashboardComponent },
            { path: 'users', component: AdminUserManagement },
            { path: 'classes', component: ClassManagementComponent },
            { path: 'categories', component: AdminCategoryComponent },
            { path: 'equipment-types', component: AdminEquipmentTypeComponent },
            { path: 'equipment', component: AdminEquipmentComponent },
            { path: '', redirectTo: 'dashboard', pathMatch: 'full' }
        ]
    },
    {
        path: 'teacher',
        component: TeacherLayoutComponent,
        children: [
            { path: 'equipment-list', component: TeacherEquipmentListComponent },
            { path: 'borrow-request-personal', component: TeacherBorrowRequestPersonalComponent },
            { path: 'borrow-request-class', component: TeacherBorrowRequestClassComponent },
            { path: 'history', component: BorrowHistoryComponent },
            { path: 'profile', component: UserProfileComponent },
            { path: '', redirectTo: 'equipment-list', pathMatch: 'full' }
        ]
    },
    { path: '', redirectTo: '/login', pathMatch: 'full' }
];