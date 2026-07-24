import { Component, OnInit, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClient } from '@angular/common/http';
import { environment } from '../../../../environments/environment.development';

@Component({
  selector: 'app-user-profile',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './profile.html'
})
export class UserProfileComponent implements OnInit {
  profile: any = {
    fullName: '',
    email: '',
    codeIdentify: '',
    role: ''
  };

  // Profile Form
  isLoading = true;
  isSavingProfile = false;
  profileSuccess = '';
  profileError = '';

  // Change Password Form
  currentPassword = '';
  newPassword = '';
  confirmPassword = '';
  isSavingPassword = false;
  passwordSuccess = '';
  passwordError = '';

  activeTab: 'info' | 'password' = 'info';

  constructor(
    private http: HttpClient,
    private cdr: ChangeDetectorRef
  ) { }

  ngOnInit(): void {
    this.loadProfile();
  }

  loadProfile(): void {
    this.isLoading = true;
    this.cdr.detectChanges();

    this.http.get<any>(`${environment.apiUrl}/users/profile`).subscribe({
      next: (data) => {
        this.profile = data;
        this.isLoading = false;
        this.cdr.detectChanges();
      },
      error: (err) => {
        console.error('Lỗi tải thông tin cá nhân:', err);
        // Fallback to localStorage info if endpoint fails
        this.profile.fullName = localStorage.getItem('fullName') || '';
        this.profile.role = localStorage.getItem('role') || '';
        this.isLoading = false;
        this.cdr.detectChanges();
      }
    });
  }

  updateProfile(): void {
    if (!this.profile.fullName || !this.profile.email) {
      this.profileError = 'Vui lòng nhập đầy đủ Họ tên và Email.';
      return;
    }

    this.isSavingProfile = true;
    this.profileSuccess = '';
    this.profileError = '';

    this.http.put<any>(`${environment.apiUrl}/users/profile`, {
      fullName: this.profile.fullName,
      email: this.profile.email
    }).subscribe({
      next: (res) => {
        this.isSavingProfile = false;
        this.profileSuccess = 'Đã cập nhật thông tin cá nhân thành công!';
        localStorage.setItem('fullName', this.profile.fullName);
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.isSavingProfile = false;
        this.profileError = err.error?.message || 'Không thể cập nhật thông tin cá nhân.';
        this.cdr.detectChanges();
      }
    });
  }

  changePassword(): void {
    if (!this.currentPassword || !this.newPassword || !this.confirmPassword) {
      this.passwordError = 'Vui lòng nhập đầy đủ mật khẩu hiện tại và mật khẩu mới.';
      return;
    }

    if (this.newPassword !== this.confirmPassword) {
      this.passwordError = 'Mật khẩu mới và xác nhận mật khẩu không khớp nhau.';
      return;
    }

    if (this.newPassword.length < 6) {
      this.passwordError = 'Mật khẩu mới phải có ít nhất 6 ký tự.';
      return;
    }

    this.isSavingPassword = true;
    this.passwordSuccess = '';
    this.passwordError = '';

    this.http.post<any>(`${environment.apiUrl}/users/change-password`, {
      currentPassword: this.currentPassword,
      newPassword: this.newPassword
    }).subscribe({
      next: (res) => {
        this.isSavingPassword = false;
        this.passwordSuccess = res.message || 'Đổi mật khẩu thành công!';
        this.currentPassword = '';
        this.newPassword = '';
        this.confirmPassword = '';
        this.cdr.detectChanges();
      },
      error: (err) => {
        this.isSavingPassword = false;
        this.passwordError = err.error?.message || 'Đổi mật khẩu thất bại. Vui lòng kiểm tra lại mật khẩu hiện tại!';
        this.cdr.detectChanges();
      }
    });
  }
}
