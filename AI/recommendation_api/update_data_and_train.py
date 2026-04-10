import pandas as pd
import pyodbc
import pickle
from surprise import Dataset, Reader, SVD
from surprise.model_selection import train_test_split
from surprise import accuracy

# 1. Kết nối DB và đọc dữ liệu
conn_str = (
    'DRIVER={ODBC Driver 17 for SQL Server};'
    'SERVER=localhost;DATABASE=DealzDatabase;Trusted_Connection=yes;'
)
query = """
SELECT 
    o.UserID,
    od.ProductID,
    od.Quantity,
    o.OrderDate
FROM 
    Orders o
JOIN 
    OrderDetails od ON o.OrderID = od.OrderID
JOIN 
    Products p ON od.ProductID = p.ProductID
"""
new_df = pd.read_sql(query, pyodbc.connect(conn_str))
new_df = new_df.rename(columns={"Quantity": "Rating"})
new_df["Rating"] = new_df["Rating"].clip(upper=5).astype(float)

# Load thông tin danh mục sản phẩm
product_query = "SELECT ProductID, CategoryID FROM Products"
product_df = pd.read_sql(product_query, pyodbc.connect(conn_str))
product_category_map = dict(
    zip(product_df['ProductID'], product_df['CategoryID']))

# Lưu lại để dùng trong API
with open("product_categories.pkl", "wb") as f:
    pickle.dump(product_category_map, f)

# 2. Đọc dữ liệu cũ (nếu có)
try:
    old_df = pd.read_csv("purchase_history.csv")
except FileNotFoundError:
    old_df = pd.DataFrame(columns=["UserID", "ProductID", "Rating"])

# 3. Kết hợp và loại bỏ trùng lặp
combined_df = pd.concat([old_df, new_df[["UserID", "ProductID", "Rating"]]])
combined_df.drop_duplicates(inplace=True)

# 4. Lưu lại file CSV
combined_df.to_csv("purchase_history.csv", index=False)
print("Du lieu da duoc luu vao 'purchase_history.csv'.")

# 5. Huấn luyện mô hình mới
reader = Reader(rating_scale=(1, 5))
data = Dataset.load_from_df(
    combined_df[['UserID', 'ProductID', 'Rating']], reader)
trainset, testset = train_test_split(data, test_size=0.2)

model = SVD()
model.fit(trainset)

predictions = model.test(testset)
rmse = accuracy.rmse(predictions)
print(f"Huan luyen xong - RMSE: {rmse:.4f}")

# 6. Lưu model
with open("recommendation_model.pkl", "wb") as f:
    pickle.dump(model, f)

# 7. Lưu danh sách sản phẩm
product_ids = combined_df['ProductID'].unique().tolist()
with open("product_ids.pkl", "wb") as f:
    pickle.dump(product_ids, f)

print("Model va danh sach san pham da duoc luu.")
