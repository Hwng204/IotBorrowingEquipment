import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../../core/services/auth';
import { ToastService } from '../../../core/services/toast'; // <-- IMPORT DÒNG NÀY
import { Router } from '@angular/router';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './register.html',
  styleUrl: './register.css'
})
export class RegisterComponent {
  registerData = { fullName: '', email: '', password: '', codeIdentify: '' };

  constructor(
    private authService: AuthService,
    private toastService: ToastService, // <-- INJECT VÀO ĐÂY
    private router: Router
  ) { }

  onRegister(): void {
    this.authService.register(this.registerData).subscribe({
      next: (res) => {
        // Hiện toast xanh báo đăng ký thành công
        this.toastService.showSuccess(res.message || 'Đăng ký tài khoản thành công!');
        this.router.navigate(['/login']);
      },
      error: (err) => {
        // Hiện toast đỏ nếu trùng dữ liệu
        this.toastService.showError(err.error?.message || 'Đăng ký thất bại!');
      }
    });
  }

  goToLogin(): void { this.router.navigate(['/login']); }
}