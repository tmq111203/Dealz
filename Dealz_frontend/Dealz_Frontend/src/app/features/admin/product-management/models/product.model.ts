export interface InputProductVm {
    name: string;
    description: string;
    price: number;
    stock: number;
    image: string;
    categoryID: number;
    sellerID: number;
    createdAt: string; // hoặc Date nếu bạn sử dụng Date object trong frontend
}

export interface ProductVm extends InputProductVm {
    productID: number;
}