import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet, RouterModule, Router } from '@angular/router';
import { ToastService } from '../../services/toast';

@Component({
  selector: 'app-teacher-layout',
  standalone: true,
  imports: [CommonModule, RouterOutlet, RouterModule],
  templateUrl: './teacher-layout.html',
  styleUrl: './teacher-layout.css'
})
export class TeacherLayoutComponent implements OnInit {
  username: string = 'Giảng viên';

  constructor(public toastService: ToastService, private router: Router) { }

  ngOnInit(): void {
    this.username = localStorage.getItem('fullName') || 'Giảng viên';
  }

  onLogout(): void {
    localStorage.clear();
    this.toastService.showSuccess('Đăng xuất thành công!');
    this.router.navigate(['/login']);
  }
}
