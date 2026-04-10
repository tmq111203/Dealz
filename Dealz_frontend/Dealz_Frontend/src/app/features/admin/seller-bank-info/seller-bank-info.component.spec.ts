import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SellerBankInfoComponent } from './seller-bank-info.component';

describe('SellerBankInfoComponent', () => {
  let component: SellerBankInfoComponent;
  let fixture: ComponentFixture<SellerBankInfoComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [SellerBankInfoComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SellerBankInfoComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
