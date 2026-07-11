import { TestBed } from '@angular/core/testing';

import { BorrowRequest } from './borrow-request';

describe('BorrowRequest', () => {
  let service: BorrowRequest;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(BorrowRequest);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
