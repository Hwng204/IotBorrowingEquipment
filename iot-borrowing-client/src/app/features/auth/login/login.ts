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
    private toastService: ToastService, // <-- INJECT VÀO ĐÂY
    private router: Router
  ) { }

  onSubmit(): void {
    this.authService.login(this.loginData).subscribe({
      next: (res) => {
        // Thay alert bằng Toast góc phải
        this.toastService.showSuccess(`Chào mừng ${res.fullName}!`);

        if (res.role === 'Admin' || res.role === 'Staff') {
          this.router.navigate(['/staff/request-management']);
        } else {
          this.router.navigate(['/user/equipment-list']);
        }
      },
      error: (err) => {
        // Bắn toast lỗi đỏ nếu đăng nhập thất bại
        this.toastService.showError(err.error?.message || 'Sai tài khoản hoặc mật khẩu!');
      }
    });
  }

  goToRegister(): void { this.router.navigate(['/register']); }
}