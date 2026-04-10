import pandas as pd
from fastapi import FastAPI
from fastapi.middleware.cors import CORSMiddleware
import pickle

app = FastAPI()

app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],  # hoặc giới hạn theo domain frontend
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)


@app.get("/recommend/{user_id}")
def recommend_products(user_id: int, top_n: int = 5):
    # Load model mới nhất
    with open("recommendation_model.pkl", "rb") as f:
        model = pickle.load(f)

    # Load danh sách sản phẩm mới nhất
    with open("product_ids.pkl", "rb") as f:
        product_ids = pickle.load(f)

    # Load danh mục sản phẩm mới nhất
    with open("product_categories.pkl", "rb") as f:
        product_category_map = pickle.load(f)

    # Load lịch sử mua hàng mới nhất
    purchase_df = pd.read_csv("purchase_history.csv")

    # 1. Danh mục người dùng từng mua
    user_products = purchase_df[purchase_df['UserID'] == user_id]['ProductID']
    user_categories = set(
        product_category_map.get(pid)
        for pid in user_products
        if pid in product_category_map
    )

    # 2. Dự đoán rating cho tất cả sản phẩm
    predictions = []
    for pid in product_ids:
        est = model.predict(user_id, pid).est
        category_id = product_category_map.get(pid)
        is_same_category = category_id in user_categories
        predictions.append((pid, est, is_same_category))

    # 3. Ưu tiên sản phẩm cùng danh mục trước, rồi theo điểm
    predictions.sort(key=lambda x: (x[2], x[1]), reverse=True)

    # 4. Trả về top_n
    top_predictions = predictions[:top_n]

    return {
        "user_id": user_id,
        "recommendations": [
            {"product_id": pid, "score": round(score, 2)}
            for pid, score, _ in top_predictions
        ]
    }
