import { ErrorMessage, Field } from "formik";
import React from "react";

type Props = {
  name: string;
  type?: string;
  placeHolder?: string;
  className?: string;
  onChange?: (event: React.ChangeEvent<HTMLInputElement>) => void; 
};

const FileInput = (props: Props) => {
  return (
    <div className="mb-4">
      <Field
        type={props.type || "text"}
        name={props.name}
        placeholder={props.placeHolder}
        className="form-control"
        onChange={props.onChange} 
        required
      >
      </Field>
      <ErrorMessage name={props.name}>
        {(message) => <span className="text-danger">{message}</span>}
      </ErrorMessage>
    </div>
  );
};

export default FileInput;