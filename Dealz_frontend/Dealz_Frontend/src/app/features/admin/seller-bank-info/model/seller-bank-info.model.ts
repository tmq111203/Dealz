export interface SellerBankInfoVm {
    sellerBankId: number;
    sellerId: number;
    bankName: string;
    accountNumber: string;
    accountHolder: string;
    createdAt: Date;
}

export interface InputSellerBankInfoVm {
    sellerId: number;
    bankName: string;
    accountNumber: string;
    accountHolder: string;
    createdAt: Date;
}