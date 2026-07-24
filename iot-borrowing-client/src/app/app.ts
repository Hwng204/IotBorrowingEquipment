import { Component, OnInit, ChangeDetectorRef } from '@angular/core'; 
import { CommonModule } from '@angular/common';
import { RouterOutlet } from '@angular/router';
import { ToastService } from './core/services/toast';
import { LoadingService } from './core/services/loading';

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
  isLoading: boolean = false;

  constructor(
    private toastService: ToastService,
    private loadingService: LoadingService,
    private cdr: ChangeDetectorRef 
  ) { }

  ngOnInit() {
    // Nghe tín hiệu Toast
    this.toastService.toast$.subscribe(toast => {
      this.message = toast.message;
      this.type = toast.type;
      this.visible = toast.visible;

      // ÉP ANGULAR PHẢI VẼ LẠI GIAO DIỆN NGAY LẬP TỨC (Bật hay Ẩn đều phải nhận lệnh ngay)
      this.cdr.detectChanges();
    });

    // Nghe tín hiệu Loading
    this.loadingService.isLoading$.subscribe(status => {
      this.isLoading = status;
      this.cdr.detectChanges(); // Ép cập nhật trạng thái xoay loading
    });
  }
}