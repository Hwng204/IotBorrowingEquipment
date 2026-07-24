import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterModule } from '@angular/router';
import { AuthService } from '../../services/auth';
import { ToastService } from '../../services/toast';

@Component({
  selector: 'app-admin-layout',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './admin-layout.html',
  styleUrls: ['./admin-layout.css']
})
export class AdminLayoutComponent implements OnInit {
  username: string = '';

  constructor(
    private authService: AuthService,
    private router: Router,
    public toastService: ToastService
  ) { }

  ngOnInit(): void {
    this.username = localStorage.getItem('fullName') || 'Admin';
  }

  onLogout(): void {
    this.authService.logout();
    this.toastService.showSuccess('Đăng xuất thành công!');
    this.router.navigate(['/login']);
  }
}
