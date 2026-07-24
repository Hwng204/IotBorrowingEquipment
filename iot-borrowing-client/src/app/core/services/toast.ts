import { Injectable } from '@angular/core';
import { Subject } from 'rxjs';

@Injectable({
    providedIn: 'root'
})
export class ToastService {
    toast$ = new Subject<{ message: string, type: 'success' | 'error', visible: boolean }>();

    // Tạo 2 biến để lưu vết bộ đếm thời gian ngầm
    private showTimeoutId: any;
    private hideTimeoutId: any;

    showSuccess(message: string) {
        // XÓA SẠCH bộ đếm cũ nếu có thông báo trước đó đang chạy dở
        if (this.showTimeoutId) clearTimeout(this.showTimeoutId);
        if (this.hideTimeoutId) clearTimeout(this.hideTimeoutId);

        // 1. Trì hoãn nhẹ để bật Toast lên
        this.showTimeoutId = setTimeout(() => {
            this.toast$.next({ message, type: 'success', visible: true });
        }, 0);

        // 2. Thiết lập bộ đếm 5 giây để ẩn Toast
        this.hideTimeoutId = setTimeout(() => {
            this.toast$.next({ message: '', type: 'success', visible: false });
        }, 5000);
    }

    showError(message: string) {
        // XÓA SẠCH bộ đếm cũ tránh chồng chéo luồng dữ liệu
        if (this.showTimeoutId) clearTimeout(this.showTimeoutId);
        if (this.hideTimeoutId) clearTimeout(this.hideTimeoutId);

        this.showTimeoutId = setTimeout(() => {
            this.toast$.next({ message, type: 'error', visible: true });
        }, 0);

        this.hideTimeoutId = setTimeout(() => {
            this.toast$.next({ message: '', type: 'error', visible: false });
        }, 5000);
    }
}