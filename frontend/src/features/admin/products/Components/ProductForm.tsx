import { useEffect } from "react";
import { Button, Form, Input, InputNumber, Space } from "antd";

import type {
  Product,
  ProductSaveRequest,
} from "@/features/products/types/product.types";
interface ProductFormProps {
  initialValues?: Product;
  loading?: boolean;
  onSubmit: (values: ProductSaveRequest) => void;
  onCancel: () => void;
}

interface ProductFormValues {
  title: string;
  mainCategory: string;
  subCategory: string;
  thumbnail: string;
  images: string[];
  price: number | null;
  originalPrice: number | null;
  rating: number | null;
  numberOfRatings: number | null;
  externalUrl: string;
}

const defaultValues: ProductFormValues = {
  title: "",
  mainCategory: "",
  subCategory: "",
  thumbnail: "",
  images: [],
  price: null,
  originalPrice: null,
  rating: 0,
  numberOfRatings: 0,
  externalUrl: "",
};

const ProductForm = ({
  initialValues,
  loading = false,
  onSubmit,
  onCancel,
}: ProductFormProps) => {
  const [form] = Form.useForm<ProductFormValues>();

  useEffect(() => {
    if (!initialValues) {
      form.setFieldsValue(defaultValues);
      return;
    }

    form.setFieldsValue({
      title: initialValues.title ?? "",
      mainCategory: initialValues.mainCategory ?? "",
      subCategory: initialValues.subCategory ?? "",
      thumbnail: initialValues.thumbnail ?? "",
      images: initialValues.images ?? [],
      price: initialValues.price,
      originalPrice: initialValues.originalPrice,
      rating: initialValues.rating ?? 0,
      numberOfRatings: initialValues.numberOfRatings ?? 0,
      externalUrl: initialValues.externalUrl ?? "",
    });
  }, [initialValues, form]);

  const handleSubmit = (values: ProductFormValues) => {
    const productData: ProductSaveRequest = {
      title: values.title.trim(),
      mainCategory: values.mainCategory.trim(),
      subCategory: values.subCategory.trim(),
      thumbnail: values.thumbnail.trim(),

      images: (values.images ?? [])
        .map((image) => image.trim())
        .filter(Boolean),

      price: values.price!,
      originalPrice: values.originalPrice!,
      rating: values.rating ?? 0,
      numberOfRatings: values.numberOfRatings ?? 0,
      externalUrl: values.externalUrl?.trim() ?? "",
    };

    onSubmit(productData);
  };

  return (
    <Form<ProductFormValues>
      form={form}
      layout="vertical"
      initialValues={defaultValues}
      onFinish={handleSubmit}
    >
      <Form.Item
        name="title"
        label="Product Name"
        rules={[
          { required: true, whitespace: true, message: "Enter product name" },
          { min: 2, message: "At least 2 characters required" },
          { max: 250, message: "Maximum 250 characters allowed" },
        ]}
      >
        <Input placeholder="Enter product name" />
      </Form.Item>

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
        <Form.Item
          name="mainCategory"
          label="Main Category"
          rules={[
            {
              required: true,
              whitespace: true,
              message: "Enter main category",
            },
          ]}
        >
          <Input placeholder="e.g. Mobiles & Tablets" />
        </Form.Item>

        <Form.Item
          name="subCategory"
          label="Subcategory"
          rules={[
            { required: true, whitespace: true, message: "Enter subcategory" },
          ]}
        >
          <Input placeholder="e.g. Smartphones" />
        </Form.Item>
      </div>

      <Form.List name="images">
        {(fields, { add, remove }) => (
          <div>
            <label className="mb-2 block font-medium">
              Additional Image URLs
            </label>

            {fields.map((field, index) => (
              <div key={field.key} className="mb-2 flex gap-2">
                <Form.Item
                  {...field}
                  className="mb-0 flex-1"
                  rules={[
                    {
                      type: "url",
                      message: "Enter a valid image URL",
                    },
                  ]}
                >
                  <Input placeholder={`Image URL ${index + 1}`} />
                </Form.Item>

                <Button danger onClick={() => remove(field.name)}>
                  Remove
                </Button>
              </div>
            ))}

            <Button type="dashed" block onClick={() => add("")}>
              + Add Image URL
            </Button>
          </div>
        )}
      </Form.List>

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2">
        <Form.Item
          name="price"
          label="Selling Price (₹)"
          rules={[
            {
              required: true,
              type: "number",
              min: 0.01,
              message: "Enter a valid selling price",
            },
          ]}
        >
          <InputNumber min={0.01} precision={2} className="w-full" />
        </Form.Item>

        <Form.Item
          name="originalPrice"
          label="Original Price (₹)"
          rules={[
            {
              required: true,
              type: "number",
              min: 0.01,
              message: "Enter a valid original price",
            },
          ]}
        >
          <InputNumber min={0.01} precision={2} className="w-full" />
        </Form.Item>

        <Form.Item
          name="rating"
          label="Rating"
          rules={[
            {
              required: true,
              type: "number",
              min: 0,
              max: 5,
              message: "Rating must be between 0 and 5",
            },
          ]}
        >
          <InputNumber
            min={0}
            max={5}
            step={0.1}
            precision={1}
            className="w-full"
          />
        </Form.Item>

        <Form.Item
          name="numberOfRatings"
          label="Number of Ratings"
          rules={[
            {
              required: true,
              type: "number",
              min: 0,
              message: "Enter a valid number",
            },
          ]}
        >
          <InputNumber min={0} precision={0} className="w-full" />
        </Form.Item>
      </div>

      <Form.Item
        name="externalUrl"
        label="External Product URL"
        rules={[{ type: "url", message: "Enter a valid URL" }]}
      >
        <Input placeholder="https://example.com/product" />
      </Form.Item>

      <Space className="flex justify-end pt-4">
        <Button onClick={onCancel} disabled={loading}>
          Cancel
        </Button>

        <Button type="primary" htmlType="submit" loading={loading}>
          {initialValues ? "Update Product" : "Create Product"}
        </Button>
      </Space>
    </Form>
  );
};

export default ProductForm;
