export interface PromotionVm {
    promoID: number;
    code: string;
    discount: number;
    startDate: string;
    endDate: string;
    isActive: boolean;
}

export interface InputPromotionVm {
    code: string;
    discount: number;
    startDate: string;
    endDate: string;
    isActive: boolean;
}