import { Modal } from "antd";
import { AddressForm } from "./AddressForm";
import type { AddressRequest } from "../types/address.types";

interface AddressModalProps {
  open: boolean;
  isSaving: boolean;
  onSubmit: (values: AddressRequest) => void;
  onCancel: () => void;
}

export const AddressModal = ({
  open,
  isSaving,
  onSubmit,
  onCancel,
}: AddressModalProps) => {
  return (
    <Modal
      title="Add New Address"
      width="min(680px, calc(100vw - 24px))"
      open={open}
      onCancel={onCancel}
      footer={null}
      destroyOnHidden
    >
      <AddressForm
        isSaving={isSaving}
        onSubmit={onSubmit}
        onCancel={onCancel}
      />
    </Modal>
  );
};
