import { TestBed } from '@angular/core/testing';

import { SellerBankInfoService } from './seller-bank-info.service';

describe('SellerBankInfoService', () => {
  let service: SellerBankInfoService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(SellerBankInfoService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
