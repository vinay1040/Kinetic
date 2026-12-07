import { Spin } from "antd";

interface KineticLoaderProps {
  label?: string;
}

const KineticLoader = ({ label }: KineticLoaderProps) => {
  return (
    <div className="flex flex-col gap-2 min-h-[60vh] items-center justify-center">
      <Spin
        indicator={
          <div
            className="animate-spin rounded-full border-[3px] border-transparent border-t-primary motion-reduce:animate-none"
            style={{ width: 38, height: 38 }}
          />
        }
      />
      <p className="text-sm text-blue-300 font-semibold">{label}</p>
    </div>
  );
};

export default KineticLoader;