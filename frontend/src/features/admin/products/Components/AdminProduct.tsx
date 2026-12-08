
import { useState } from "react";
import { Button, Input, Table, Alert } from "antd";
import type { TableColumnsType } from "antd";
import { SearchOutlined, PlusOutlined } from "@ant-design/icons";

import { useProducts } from "@/hooks/products/useProducts";
import type { Product } from "@/features/products/types/product.types";
import { formatCurrency } from "@/utils/formatCurrency";

const AdminProduct = () => {
  const [page, setPage] = useState(1);
  const [search, setSearch] = useState("");

  const pageSize = 10;

  const { data, isPending, isError, refetch } = useProducts(
    page,
    pageSize,
    { search },
  );

  const products = data?.products ?? [];

  const columns: TableColumnsType<Product> = [
    {
      title: "Product",
      key: "product",
      render: (_, product) => (
        <div className="flex items-center gap-3">
          <img
            src={product.thumbnail}
            alt={product.title}
            className="h-12 w-12 rounded-lg border border-slate-200 object-contain"
          />
          <div className="min-w-0">
            <p className="max-w-xs truncate font-medium text-slate-800">
              {product.title}
            </p>
            <p className="text-xs text-slate-500">
              {product.subCategory}
            </p>
          </div>
        </div>
      ),
    },
    {
      title: "Category",
      dataIndex: "mainCategory",
      key: "mainCategory",
    },
    {
      title: "Price",
      dataIndex: "price",
      key: "price",
      render: (price: number | null) => formatCurrency(price),
    },
    {
      title: "Rating",
      dataIndex: "rating",
      key: "rating",
      render: (rating: number | null) =>
        rating !== null ? rating.toFixed(1) : "—",
    },
  ];

  return (
    <div className="space-y-6">
      <div className="flex flex-wrap items-center justify-between gap-4">
        <div>
          <h1 className="text-2xl font-semibold text-slate-900">
            Products
          </h1>
          <p className="mt-1 text-sm text-slate-500">
            Manage your product catalogue.
          </p>
        </div>

        <Button type="primary" icon={<PlusOutlined />}>
          Add Product
        </Button>
      </div>

      <Input
        allowClear
        prefix={<SearchOutlined className="text-slate-400" />}
        placeholder="Search products..."
        value={search}
        onChange={(event) => {
          setSearch(event.target.value);
          setPage(1);
        }}
        className="max-w-md"
      />

      {isError ? (
        <Alert
          type="error"
          showIcon
          title="Unable to load products"
          description="Please try again."
          action={
            <Button size="small" onClick={() => refetch()}>
              Retry
            </Button>
          }
        />
      ) : (
        <div className="rounded-lg border border-slate-200 bg-white">
          <Table<Product>
            rowKey="id"
            columns={columns}
            dataSource={products}
            loading={isPending}
            scroll={{ x: true }}
            pagination={{
              current: page,
              pageSize,
              total: data?.totalProducts ?? 0,
              showSizeChanger: false,
              onChange: (nextPage) => setPage(nextPage),
              showTotal: (total) => `Total ${total} products`,
            }}
          />
        </div>
      )}
    </div>
  );
};

export default AdminProduct;
