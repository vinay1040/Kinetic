
import { useEffect } from "react";
import { Button, Checkbox, Form, Input } from "antd";
import type { Address, AddressRequest } from "../types/address.types";

interface AddressFormProps {
  initialAddress?: Address | null;
  isSaving: boolean;
  onSubmit: (values: AddressRequest) => void;
  onCancel: () => void;
}

export const AddressForm = ({
  initialAddress,
  isSaving,
  onSubmit,
  onCancel,
}: AddressFormProps) => {
  const [form] = Form.useForm<AddressRequest>();

  useEffect(() => {
    form.setFieldsValue({
      label: initialAddress?.label ?? "Home",
      fullName: initialAddress?.fullName ?? "",
      phone: initialAddress?.phone ?? "",
      addressLine1: initialAddress?.addressLine1 ?? "",
      addressLine2: initialAddress?.addressLine2 ?? "",
      city: initialAddress?.city ?? "",
      state: initialAddress?.state ?? "",
      postalCode: initialAddress?.postalCode ?? "",
      country: initialAddress?.country ?? "India",
      isDefault: initialAddress?.isDefault ?? false,
    });
  }, [form, initialAddress]);

  return (
    <Form
      form={form}
      layout="vertical"
      onFinish={onSubmit}
      className="w-full space-y-6"
    >
      {/* Contact Information */}
      <section className="space-y-4">
        <div>
          <h3 className="text-base font-semibold text-gray-900">
            Contact information
          </h3>
          <p className="text-sm text-gray-500">
            Details of the person receiving the order.
          </p>
        </div>

        <div className="grid grid-cols-1 gap-x-5 sm:grid-cols-2">
          <Form.Item
            name="fullName"
            label="Full name"
            rules={[
              {
                required: true,
                whitespace: true,
                message: "Enter the recipient's name",
              },
            ]}
          >
            <Input autoComplete="name" placeholder="Recipient name" />
          </Form.Item>

          <Form.Item
            name="phone"
            label="Phone number"
            rules={[
              {
                required: true,
                whitespace: true,
                message: "Enter a phone number",
              },
            ]}
          >
            <Input autoComplete="tel" placeholder="Phone number" />
          </Form.Item>
        </div>
      </section>

      <div className="border-t border-gray-200" />

      {/* Delivery Address */}
      <section className="space-y-4">
        <div>
          <h3 className="text-base font-semibold text-gray-900">
            Delivery address
          </h3>
          <p className="text-sm text-gray-500">
            Enter the complete address where your order should be delivered.
          </p>
        </div>

        <Form.Item
          name="addressLine1"
          label="Address line 1"
          rules={[
            {
              required: true,
              whitespace: true,
              message: "Enter your address",
            },
          ]}
        >
          <Input placeholder="House number, street, area" />
        </Form.Item>

        <Form.Item name="addressLine2" label="Address line 2">
          <Input placeholder="Apartment, landmark (optional)" />
        </Form.Item>

        <div className="grid grid-cols-1 gap-x-5 sm:grid-cols-2 lg:grid-cols-3">
          <Form.Item
            name="city"
            label="City"
            rules={[
              { required: true, whitespace: true, message: "Enter a city" },
            ]}
          >
            <Input autoComplete="address-level2" placeholder="City" />
          </Form.Item>

          <Form.Item
            name="state"
            label="State"
            rules={[
              { required: true, whitespace: true, message: "Enter a state" },
            ]}
          >
            <Input autoComplete="address-level1" placeholder="State" />
          </Form.Item>

          <Form.Item
            name="postalCode"
            label="Postal code"
            rules={[
              {
                required: true,
                whitespace: true,
                message: "Enter a postal code",
              },
            ]}
          >
            <Input autoComplete="postal-code" placeholder="Postal code" />
          </Form.Item>

          <Form.Item
            name="country"
            label="Country"
            rules={[
              { required: true, whitespace: true, message: "Enter a country" },
            ]}
          >
            <Input autoComplete="country-name" placeholder="Country" />
          </Form.Item>
        </div>
      </section>

      <div className="border-t border-gray-200" />

      {/* Address Preferences */}
      <section className="space-y-4">
        <div>
          <h3 className="text-base font-semibold text-gray-900">
            Address preferences
          </h3>
          <p className="text-sm text-gray-500">
            Organize and manage your saved address.
          </p>
        </div>

        <div className="grid grid-cols-1 items-end gap-x-5 sm:grid-cols-2">
          <Form.Item
            name="label"
            label="Address label"
            rules={[
              { required: true, whitespace: true, message: "Enter a label" },
            ]}
          >
            <Input placeholder="Home, Work, etc." />
          </Form.Item>

          <Form.Item
            name="isDefault"
            valuePropName="checked"
            className="sm:pb-1"
          >
            <Checkbox>Set as default address</Checkbox>
          </Form.Item>
        </div>
      </section>

      {/* Actions */}
      <div className="flex justify-end gap-3 border-t border-gray-200 pt-5">
        <Button onClick={onCancel} disabled={isSaving}>
          Cancel
        </Button>

        <Button type="primary" htmlType="submit" loading={isSaving}>
          {initialAddress ? "Save changes" : "Add address"}
        </Button>
      </div>
    </Form>
  );
};
