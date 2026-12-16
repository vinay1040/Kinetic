import { Spin } from "antd";
import { LoadingOutlined } from "@ant-design/icons";

export const Loader = () => {
  return (
    <div className="flex flex-col gap-2 min-h-[60vh] items-center justify-center">
      <Spin
        fullscreen
        indicator={<LoadingOutlined style={{ fontSize: 48 }} spin />}
      />
    </div>
  );
};
