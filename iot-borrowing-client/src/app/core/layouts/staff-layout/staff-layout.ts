import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { AuthService } from '../../services/auth';
import { ToastService } from '../../services/toast';

@Component({
  selector: 'app-staff-layout',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './staff-layout.html',
  styleUrls: ['./staff-layout.css']
})
export class StaffLayoutComponent implements OnInit {
  username: string = '';

  constructor(
    private authService: AuthService,
    private router: Router,
    public toastService: ToastService
  ) { }

  ngOnInit(): void {
    // Lấy họ tên hiển thị lên Header giống hệt layout User
    this.username = localStorage.getItem('fullName') || 'Staff';
  }

  onLogout(): void {
    this.authService.logout();
    this.toastService.showSuccess('Đăng xuất thành công!');
    this.router.navigate(['/login']);
  }
}