import React from "react";
import {Route, Routes} from "react-router-dom";
import Login from "../../pages/Login/Login";

type Props = {};

const RouteDefinitions = (props: Props) => {
	return (
		<Routes>
			<Route path="/" element={<Login />} />
			{/* <Route path="/about" element={<About />} />
			<Route path="*" element={<NotFound />} /> */}
		</Routes>
	);
};

export default RouteDefinitions;