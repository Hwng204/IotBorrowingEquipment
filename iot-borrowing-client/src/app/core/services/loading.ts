import { Injectable } from '@angular/core';
import { Subject } from 'rxjs';

@Injectable({
    providedIn: 'root'
})
export class LoadingService {
    // Thay đổi thành Subject thường để tránh tự động phát giá trị ban đầu đồng bộ
    private loadingSubject = new Subject<boolean>();
    isLoading$ = this.loadingSubject.asObservable();

    show() {
        // Bọc vào setTimeout thời gian bằng 0 để đẩy việc đổi trạng thái xuống chu kỳ sau của Angular
        setTimeout(() => {
            this.loadingSubject.next(true);
        });
    }

    hide() {
        setTimeout(() => {
            this.loadingSubject.next(false);
        });
    }
}