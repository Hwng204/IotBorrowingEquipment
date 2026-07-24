import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BorrowRequestClass } from './borrow-request-class';

describe('BorrowRequestClass', () => {
  let component: BorrowRequestClass;
  let fixture: ComponentFixture<BorrowRequestClass>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BorrowRequestClass],
    }).compileComponents();

    fixture = TestBed.createComponent(BorrowRequestClass);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
