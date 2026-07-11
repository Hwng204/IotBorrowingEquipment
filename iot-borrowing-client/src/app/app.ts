import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet } from '@angular/router';
import { ToastService } from './core/services/toats';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {
  message: string = '';
  type: 'success' | 'error' = 'success';
  visible: boolean = false;

  constructor(private toastService: ToastService) { }

  ngOnInit() {
    // Lắng nghe xem khi nào có thông báo được bắn ra
    this.toastService.toast$.subscribe(toast => {
      this.message = toast.message;
      this.type = toast.type;
      this.visible = true;

      // Tự động tắt thông báo sau 3 giây
      setTimeout(() => {
        this.visible = false;
      }, 3000);
    });
  }
}