import React from "react";
import { Route, Routes, useLocation } from "react-router-dom";
import Login from "../../pages/Login/Login";
import Navigation from "../../layouts/Navbar/Navigation";
import FileAdd from "../../pages/FileAdd/FileAdd";
import FileList from "../../pages/FileList/FileList";
import BasicExample from "../../layouts/Navbar/Navigation";

type Props = {};

const RouteDefinitions = (props: Props) => {
  return (
    <>
      <Navigation />
      <Routes>
        <Route path="/" element={<Login />} />
        <Route path="/file" element={<FileList/>} />
        <Route path="/fileAdd" element={<FileAdd />} />
      </Routes>
    </>
  );
};

export default RouteDefinitions;
