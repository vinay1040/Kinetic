import { Button, Form, Input, message } from "antd";
import { useFormik } from "formik";
import * as Yup from "yup";
import { useAuth } from "@/features/auth/context/AuthContext";

const validationSchema = Yup.object({
  name: Yup.string()
    .min(2, "name must atleast 2 characters")
    .required("Name is required"),
  phone: Yup.string()
    .matches(/^[6-9][0-9]{9}$/, "Enter a valid 10-digit mobile number")
    .required("Phone number is required"),
});

interface ProfileFormProp {
  onCancel: () => void;
}

export const ProfileForm = ({ onCancel }: ProfileFormProp) => {
  const { user, updateProfile } = useAuth();
  const formik = useFormik({
    initialValues: {
      name: user?.name ?? "",
      phone: user?.phone ?? "",
    },

    enableReinitialize: true,

    validationSchema,

    onSubmit: async (values) => {
      try {
        await updateProfile({
          name: values.name.trim(),
          phone: values.phone.trim(),
        });
        message.success("Profile Updated successfully");
        onCancel();
      } catch {
        message.error("Unable to update your profile.Please Try again");
      }
    },
  });
  return (
    <Form layout="vertical" onFinish={formik.handleSubmit}>
      <Form.Item
        label="Full name"
        validateStatus={
          formik.touched.name && formik.errors.name ? "error" : ""
        }
        help={formik.touched.name && formik.errors.name}
      >
        <Input
          name="name"
          value={formik.values.name}
          onChange={formik.handleChange}
          onBlur={formik.handleBlur}
          placeholder="Enter your full name"
          autoComplete="name"
        />
      </Form.Item>

      <Form.Item
        label="Phone Number"
        validateStatus={
          formik.touched.phone && formik.errors.phone ? "error" : ""
        }
        help={formik.touched.phone && formik.errors.phone}
      >
        <Input
          name="phone"
          type="tel"
          value={formik.values.phone}
          onChange={formik.handleChange}
          onBlur={formik.handleBlur}
          placeholder="Enter your 10-digit phone number"
          autoComplete="tel"
        />
      </Form.Item>

      <div className="flex flex-wrap justify-end gap-3">
        <Button onClick={onCancel} disabled={formik.isSubmitting}>
          Cancel
        </Button>

        <Button type="primary" htmlType="submit" loading={formik.isSubmitting}>
          Save changes
        </Button>
      </div>
    </Form>
  );
};
