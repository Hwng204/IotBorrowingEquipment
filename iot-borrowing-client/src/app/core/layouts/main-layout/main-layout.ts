import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet, RouterModule, Router } from '@angular/router';
import { ToastService } from '../../services/toast';

@Component({
  selector: 'app-main-layout',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterModule],
  templateUrl: './main-layout.html',
  styleUrl: './main-layout.css'
})
export class MainLayoutComponent implements OnInit {
  username: string = 'Thành viên';

  constructor(public toastService: ToastService, private router: Router) { }

  ngOnInit(): void {
    this.username = localStorage.getItem('fullName') || 'Thành viên';
  }

  onLogout(): void {
    localStorage.clear();
    this.toastService.showSuccess('Đăng xuất thành công!');
    this.router.navigate(['/login']);
  }
}