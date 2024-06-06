import React, { useState } from "react";
import axios from "axios";
import { Button, Container } from "react-bootstrap";
import FormikInput from "../../components/Formik/FormikInput";
import { Form, Formik } from "formik";
import FileInput from "../../components/Formik/FileInput";

type Props = {};

const FileAdd: React.FC = () => {
  const [selectedFile, setSelectedFile] = useState<File | null>(null);
  const [fileList, setFileList] = useState<string[]>([]);

  const handleFileChange = (event: React.ChangeEvent<HTMLInputElement>) => {
    if (event.target.files && event.target.files.length > 0) {
      setSelectedFile(event.target.files[0]);
    }
  };

  const handleUpload = async () => {
    if (selectedFile) {
      const formData = new FormData();
      formData.append("file", selectedFile);

      try {
        const response = await axios.post<{ fileName: string }>(
          "/upload",
          formData,
          {
            headers: {
              "Content-Type": "multipart/form-data",
            },
          }
        );
        setFileList((prevList) => [...prevList, response.data.fileName]);
      } catch (error) {
        console.error("Error uploading file:", error);
      }
    }
  };

  const initialValues /*: userLoginRequest*/ = {
    name: "",
    file: "",
  };

  const handleLogin = async (values: any) => {};

  return (
    <Container>
      <Formik
        initialValues={initialValues}
        onSubmit={(values: any) => {
          handleLogin(values);
        }}
      >
        <Form>
          <div className="file-div">
            <label>Dosya Ekleme</label>
            <FileInput
              type="text"
              name="fname"
              className="file-add"
              placeHolder="Dosya adı"
            />
            <FileInput type="file" name="file" onChange={handleFileChange} />
            <Button  onClick={handleUpload}>
              Dosya Ekle
            </Button>
            {/* <h3>Uploaded Files:</h3>
            <ul>
              {fileList.map((file, index) => (
                <li key={index}>{file}</li>
              ))}
            </ul> */}
          </div>
        </Form>
      </Formik>
    </Container>
  );
};

export default FileAdd;
