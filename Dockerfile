# Build environment for the .NET MAUI Android app (Mão de Vaca).
# No local JDK/Android SDK: everything runs inside this container.
# iOS builds require macOS and are out of scope for this image.

ARG DOTNET_SDK_TAG=11.0
ARG JDK_TAG=25-ubuntu

FROM mcr.microsoft.com/openjdk/jdk:${JDK_TAG} AS jdk

FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_SDK_TAG}

COPY --from=jdk /usr/lib/jvm/msopenjdk-25 /usr/lib/jvm/msopenjdk-25

ENV JAVA_HOME=/usr/lib/jvm/msopenjdk-25 \
    JavaSdkDirectory=/usr/lib/jvm/msopenjdk-25 \
    ANDROID_HOME=/opt/android-sdk \
    AndroidSdkDirectory=/opt/android-sdk \
    DOTNET_CLI_TELEMETRY_OPTOUT=1 \
    DOTNET_NOLOGO=1
ENV PATH="${JAVA_HOME}/bin:${PATH}"

RUN dotnet workload install maui-android

# Android SDK (platform android-37, build-tools, platform-tools) is installed on
# first use by the official MSBuild target into the android-sdk volume:
#   dotnet build -t:InstallAndroidDependencies -f net11.0-android37 \
#     -p:AndroidSdkDirectory=/opt/android-sdk -p:AcceptAndroidSdkLicenses=True

WORKDIR /src
