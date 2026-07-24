import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-loading-spinner',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="loading-container text-center py-5">
      <div class="spinner-border text-dark custom-spinner mb-3" role="status">
        <span class="visually-hidden">Loading...</span>
      </div>
      <div class="text-muted fw-medium fs-6 loading-message">{{ message }}</div>
    </div>
  `,
  styles: [`
    .loading-container {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      min-height: 200px;
    }
    
    .custom-spinner {
      width: 2.5rem;
      height: 2.5rem;
      border-width: 0.2rem;
      animation: spinner-border .75s linear infinite;
    }

    .loading-message {
      letter-spacing: 0.5px;
      animation: pulse 1.5s infinite ease-in-out;
    }

    @keyframes pulse {
      0% { opacity: 0.6; }
      50% { opacity: 1; }
      100% { opacity: 0.6; }
    }
  `]
})
export class LoadingSpinnerComponent {
  @Input() message: string = 'Đang xử lý dữ liệu...';
}
