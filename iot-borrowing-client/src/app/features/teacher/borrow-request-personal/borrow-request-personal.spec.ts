import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BorrowRequestPersonal } from './borrow-request-personal';

describe('BorrowRequestPersonal', () => {
  let component: BorrowRequestPersonal;
  let fixture: ComponentFixture<BorrowRequestPersonal>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BorrowRequestPersonal],
    }).compileComponents();

    fixture = TestBed.createComponent(BorrowRequestPersonal);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
