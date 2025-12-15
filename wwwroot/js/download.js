window.downloadFile = (fileName, contentType, base64Data) => {
    console.log("downloadFile called", fileName);

    const link = document.createElement('a');
    link.download = fileName;
    link.href = `data:${contentType};base64,${base64Data}`;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
};
