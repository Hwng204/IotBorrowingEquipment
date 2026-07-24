import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../../core/services/auth';
import { ToastService } from '../../../core/services/toast';
import { Router } from '@angular/router';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {
  loginData = { email: '', password: '' };

  constructor(
    private authService: AuthService,
    private toastService: ToastService,
    private router: Router
  ) { }

  onSubmit(): void {
    if (!this.loginData.email || !this.loginData.password) {
      this.toastService.showError('Vui lòng nhập đầy đủ email và mật khẩu!');
      return;
    }

    this.authService.login(this.loginData).subscribe({
      next: (res) => {
        this.toastService.showSuccess('Đăng nhập thành công!');

        // Lấy role và chuyển về chữ thường để so sánh chính xác tuyệt đối, tránh lỗi lệch chữ hoa/thường
        const userRole = (res.role || '').trim().toLowerCase();

        if (userRole === 'admin') {
          this.router.navigate(['/admin/dashboard']);
        }
        else if (userRole === 'staff') {
          this.router.navigate(['/staff/dashboard']);
        }
        else if (userRole === 'teacher') {
          this.router.navigate(['/teacher/equipment-list']);
        }
        else if (userRole === 'user' || userRole === 'student') {
          this.router.navigate(['/student/equipment-list']);
        }
        else {
          this.toastService.showError('Tài khoản của bạn chưa được cấp quyền truy cập vào hệ thống!');
        }
      },
      error: (err) => {
        this.toastService.showError(err.error?.message || 'Sai tài khoản hoặc mật khẩu!');
      }
    });
  }

  goToRegister(): void {
    this.router.navigate(['/register']);
  }
}