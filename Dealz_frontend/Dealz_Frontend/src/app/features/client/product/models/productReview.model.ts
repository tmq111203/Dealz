export interface InputProductReviewVm {
    productID: number;
    userID: number;
    rating: number; // 1-5
    comment: string;
    createdAt: Date;
}

export interface ProductReviewVm {
    reviewID: number;
    productID: number;
    userID: number;
    rating: number; // 1-5
    comment: string;
    createdAt: Date;
}
export interface ReviewWithUser {
    review: any;
    userEmail: string;
}