import { TestBed } from '@angular/core/testing';

import { SellerWalletService } from './seller-wallet.service';

describe('SellerWalletService', () => {
  let service: SellerWalletService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(SellerWalletService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});
