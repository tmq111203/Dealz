export interface SellerWalletVm {
    sellerWalletId: number;
    sellerId: number;
    balance: number;
    pendingAmount: number;
    lastUpdated: Date;
}

export interface InputSellerWalletVm {
    sellerId: number;
    balance: number;
    pendingAmount: number;
    lastUpdated: Date;
}