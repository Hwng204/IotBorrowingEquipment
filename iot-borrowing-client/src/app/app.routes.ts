import { Routes } from '@angular/router';
import { Login } from './features/auth/login/login';
import { RegisterComponent } from './features/auth/register/register';

export const appRoutes: Routes = [
    { path: 'login', component: Login },
    { path: 'register', component: RegisterComponent },
    { path: '', redirectTo: '/login', pathMatch: 'full' } // Vào web là nhảy thẳng trang Login
];