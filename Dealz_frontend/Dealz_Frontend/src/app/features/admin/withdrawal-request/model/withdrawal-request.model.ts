import { SellerBankInfoVm } from "../../seller-bank-info/model/seller-bank-info.model";

export interface WithdrawalRequestVm {
    withdrawalRequestId: number;
    sellerId: number;
    amount: number;
    status: string;
    requestedAt: Date;
    processedAt?: Date;
    bankInfo?: SellerBankInfoVm | null;
}

export interface InputWithdrawalRequestVm {
    withdrawalRequestId: number;
    sellerId: number;
    amount: number;
    status: string;
    requestedAt: Date;
    processedAt?: Date;
}